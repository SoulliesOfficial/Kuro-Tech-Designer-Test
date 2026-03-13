using UnityEngine;
using UnityEditor;
using System;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;

public class LevelEditorWindow : OdinEditorWindow
{
    #region 编辑器配置
    
    [HideLabel]
    public LevelData targetData;
    
    [InfoBox("未找到全局素材库！请右键 Create -> Sokoban -> Level Editor Collection 以创建一个", 
        InfoMessageType.Warning, "@globalCollection == null")]
    [LabelText("全局素材库")]
    public LevelEditorCollection globalCollection;
    
    #endregion

    #region 笔刷工具
    
    [Space(10)]
    [BoxGroup("笔刷主设置", centerLabel: true)]
    [EnumToggleButtons]
    [HideLabel]
    [NonSerialized, ShowInInspector]
    public LevelCellType currentBrush = LevelCellType.Wall;

    [BoxGroup("次级设置", centerLabel: true)]
    [ShowIf("@currentBrush == LevelCellType.Box || currentBrush == LevelCellType.DyePool || currentBrush == LevelCellType.EndPoint")]
    [LabelText("预设颜色")]
    [EnumToggleButtons]
    [NonSerialized, ShowInInspector]
    public ColorType brushColor = ColorType.None;

    [BoxGroup("次级设置")]
    [ShowIf("@currentBrush == LevelCellType.Teleport")]
    [LabelText("传送门ID")]
    [NonSerialized, ShowInInspector]
    public int teleportId = 1;
    
    #endregion

    #region 网格数据，绘制状态，信息提示等
    
    private Vector2 _scrollPos;
    private int _hoveredTeleportId = -1;
    private bool _mouseInGridThisFrame = false;
    
    /// <summary>
    /// Odin TableMatrix 用于制作关卡的二维数组
    /// </summary>
    [Title("Grid Editor")]
    [ShowInInspector]
    [HideLabel]
    [TableMatrix(DrawElementMethod = "DrawCell", SquareCells = true, ResizableColumns = false, HideColumnIndices = true, HideRowIndices = true)]
    public LevelCell[,] gridMatrix;
    
    private bool HasWarningMessage() => !string.IsNullOrEmpty(GetRealtimeWarningMessage());

    private string GetRealtimeWarningMessage()
    {
        if (targetData == null || targetData.cells == null) return "";
        return targetData.ValidateLevelSilently();
    }
    
    [InfoBox("$GetRealtimeWarningMessage", InfoMessageType.Warning, "HasWarningMessage")]
    [HideLabel]
    [ShowInInspector]
    [ReadOnly]
    private string _warningMessageCache;
    
    #endregion

    #region 编辑器生命周期与刷新机制

    public static void OpenWindow(LevelData data)
    {
        var window = GetWindow<LevelEditorWindow>("关卡编辑器");
        window.targetData = data;
        window.wantsMouseMove = true; // 允许捕捉 MouseMove 以支持 Hover
        window.globalCollection = LevelEditorCollection.Instance;
        window.RefreshMatrix();
        window.Show();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        Undo.undoRedoPerformed += OnUndoRedo;
    }

    protected override void OnDestroy()
    {
        Undo.undoRedoPerformed -= OnUndoRedo;
        base.OnDestroy();
    }

    private void OnUndoRedo()
    {
        RefreshMatrix();
        Repaint();
    }

    private void RefreshMatrix()
    {
        if (targetData == null) return;
        
        if (targetData.cells == null || targetData.cells.Count != targetData.width * targetData.height)
        {
            targetData.ResetLevel();
        }

        gridMatrix = new LevelCell[targetData.width, targetData.height];
        for (int x = 0; x < targetData.width; x++)
        {
            for (int y = 0; y < targetData.height; y++)
            {
                var cell = targetData.GetCell(x, y);
                if (cell == null) 
                {
                    cell = new LevelCell() { x = x, y = y };
                    targetData.cells!.Add(cell);
                }
                gridMatrix[x, y] = cell;
            }
        }
    }

    protected override void OnImGUI()
    {
        if (targetData == null)
        {
            Debug.LogWarning("<color=orange>请先选择一个 Level Data 资源以编辑</color>");
            base.OnImGUI();
            return;
        }

        if (Event.current.type == EventType.MouseMove)
        {
            Repaint();
        }

        if (Event.current.type == EventType.Repaint)
        {
            if (!_mouseInGridThisFrame) _hoveredTeleportId = -1;
            _mouseInGridThisFrame = false;
        }

        _scrollPos = GUILayout.BeginScrollView(_scrollPos);
        
        base.OnImGUI();
        GUILayout.EndScrollView();
    }
    
    #endregion

    #region 核心网格绘制与交互逻辑

    private LevelCell DrawCell(Rect rect, LevelCell value)
    {
        if (value == null) return null;

        Event e = Event.current;
        bool isHovered = rect.Contains(e.mousePosition);
        
        if (isHovered) // 悬停在Teleport格子上时，记录当前悬浮的传送门ID，以供后续绘制高亮使用
        {
            _mouseInGridThisFrame = true;
            if (e.type == EventType.MouseMove || e.type == EventType.Layout)
            {
                _hoveredTeleportId = (value is TeleportCell tp) ? tp.teleportId : -1;
            }
        }
        
        if (e.type == EventType.MouseDown && e.button == 1 && isHovered) // 右键打开详细设置菜单
        {
            Vector2 screenPos = GUIUtility.GUIToScreenPoint(e.mousePosition);
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("详细设置..."), false, () => 
            {
                LevelCellEditorPopup.OpenPopup(value, targetData, screenPos);
            });
            menu.ShowAsContext();
            e.Use();
        }
        else if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0 && isHovered) // 左键点击或拖动绘制笔刷
        {
            Undo.RecordObject(targetData, "Paint Cell"); // Ctrl+Z撤销

            bool recreate = false; // 是否需要根据当前笔刷类型重建一个新的Cell实例（因为不同类型的Cell可能有不同的字段和数据结构）
            if (currentBrush is LevelCellType.Box or LevelCellType.DyePool or LevelCellType.EndPoint)
            {
                if (value is not ColoredCell)
                {
                    recreate = true;
                }
            }
            else if (currentBrush == LevelCellType.Teleport)
            {
                if (value is not TeleportCell)
                {
                    recreate = true;
                }
            }
            else
            {
                if (value.GetType() != typeof(LevelCell))
                {
                    recreate = true;
                }
            }

            if (recreate)
            {
                LevelCell updatedCell = currentBrush switch
                {
                    LevelCellType.Box or LevelCellType.DyePool or LevelCellType.EndPoint => new ColoredCell(value.x, value.y),
                    LevelCellType.Teleport => new TeleportCell(value.x, value.y),
                    _ => new LevelCell(value.x, value.y)
                };

                gridMatrix[value.x, value.y] = updatedCell;
                int idx = value.x + value.y * targetData.width;
                if (idx >= 0 && idx < targetData.cells.Count)
                {
                    targetData.cells[idx] = updatedCell;
                }
                value = updatedCell; 
            }

            value.cellType = currentBrush;
            
            if (value is ColoredCell cc)
            {
                cc.color = brushColor;
            }

            if (value is TeleportCell tc)
            {
                tc.teleportId = teleportId;
            }

            GUI.changed = true;
            EditorUtility.SetDirty(targetData);
            e.Use();
        }

        // 传送门配对黄色高亮
        bool isHighlight = (value.cellType == LevelCellType.Teleport 
                            && (value as TeleportCell)!.teleportId == _hoveredTeleportId 
                            && _hoveredTeleportId != -1);
        EditorGUI.DrawRect(rect, isHighlight ? Color.yellow : new Color(0.15f, 0.15f, 0.15f));
        
        //地板结构
        Rect innerRect = rect.Padding(isHighlight ? 3f : 1f); 
        Color baseColor = GetCellBaseColor(value.cellType);
        SirenixEditorGUI.DrawSolidRect(innerRect, baseColor); 

        //实体叠加
        Texture2D icon = GetIconTex(value.cellType);
        if (icon != null) //图标绘制
        {
            Color tintColor = GetTintColor(value);
            GUI.color = tintColor;
            GUI.DrawTexture(innerRect.Padding(4), icon, ScaleMode.ScaleToFit);
            GUI.color = Color.white; // 恢复原始色彩
        }

        // 文字标识
        if (value is TeleportCell tpRender)
        {
            DrawCellText(innerRect, tpRender.teleportId.ToString(), Color.black, 14); // 传送门编号数字常驻显示
        }
        
        //图标素材缺失兜底
        if (icon == null)
        {
            string fallbackString = GetCellIconTextFallback(value);
            if (!string.IsNullOrEmpty(fallbackString))
            {
                DrawCellText(innerRect, fallbackString, Color.black, 12);
            }
        }

        return value;
    }
    #endregion

    #region 绘制层辅助方法

    private void DrawCellText(Rect rect, string text, Color textColor, int fontSize)
    {
        GUIStyle style = new GUIStyle(EditorStyles.boldLabel);
        style.alignment = TextAnchor.LowerRight;
        style.fontSize = fontSize;
        style.normal.textColor = textColor;
        GUI.Label(new Rect(rect.x, rect.y, rect.width - 2, rect.height - 2), text, style);
    }

    private Color GetCellBaseColor(LevelCellType type)
    {
        switch (type)
        {
            case LevelCellType.Path: return Color.white;
            case LevelCellType.Wall: return Color.gray;
            case LevelCellType.Ice: return new Color(0.6f, 0.9f, 1f);
            default: return Color.white; //实体脚下必定是Path
        }
    }

    private Texture2D GetIconTex(LevelCellType type)
    {
        if (globalCollection == null) return null;
        switch (type)
        {
            case LevelCellType.Player: return globalCollection.iconPlayer;
            case LevelCellType.Box: return globalCollection.iconBox;
            case LevelCellType.DyePool: return globalCollection.iconDyePool;
            case LevelCellType.EndPoint: return globalCollection.iconEndPoint;
            case LevelCellType.Teleport: return globalCollection.iconTeleport;
            default: return null;
        }
    }

    private Color GetTintColor(LevelCell value)
    {
        if (value.cellType == LevelCellType.Player) return Color.yellow;
        if (value.cellType == LevelCellType.Teleport) return new Color(0.8f, 0.2f, 0.8f);
        
        ColorType colorVal = (value as ColoredCell)?.color ?? ColorType.None;
        switch (colorVal)
        {
            case ColorType.Red: return new Color(1f, 0.2f, 0.2f);
            case ColorType.Blue: return new Color(0.2f, 0.2f, 1f);
            case ColorType.Green: return new Color(0.2f, 1f, 0.2f);
            default: 
                if (value.cellType == LevelCellType.Box) return new Color(0.4f, 0.3f, 0.2f);
                if (value.cellType == LevelCellType.DyePool) return new Color(0.4f, 0.3f, 0.2f); 
                if (value.cellType == LevelCellType.EndPoint) return new Color(0.4f, 0.3f, 0.2f);
                return Color.white;
        }
    }

    private string GetCellIconTextFallback(LevelCell cell)
    {
        // 只有当上方Texture槽位没挂图时，才会用到这套Fallback符号兜底
        switch (cell.cellType)
        {
            case LevelCellType.Player: return "Player";
            case LevelCellType.Box: return $"Box"; 
            case LevelCellType.DyePool: return $"Dye";
            case LevelCellType.EndPoint: return $"End";
            case LevelCellType.Teleport: return $"Teleport [{((cell as TeleportCell)?.teleportId.ToString() ?? "?")}]"; 
            default: return "";
        }
    }
    #endregion
}

#region 详细编辑窗口（二级界面）
public class LevelCellEditorPopup : OdinEditorWindow
{
    [ShowInInspector]
    [HideLabel]
    [HideReferenceObjectPicker]
    private LevelCell _targetCell;
    private LevelData _parentData;
    
    public static void OpenPopup(LevelCell cell, LevelData parentData, Vector2 screenPos)
    {
        var window = GetWindow<LevelCellEditorPopup>(true, $"Edit Cell Matrix ({cell.x}, {cell.y})", true);
        window._targetCell = cell;
        window._parentData = parentData;
        window.position = new Rect(screenPos.x + 10, screenPos.y + 10, 300, 200);
        window.Show();
    }

    protected override void OnDestroy()
    {
        if (_parentData != null)
        {
            EditorUtility.SetDirty(_parentData);
        }
        base.OnDestroy();
    }
}
#endregion
