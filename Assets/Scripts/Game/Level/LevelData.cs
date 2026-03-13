using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewLevelData", menuName = "Sokoban/Level Data")]
public class LevelData : ScriptableObject
{
    [BoxGroup("关卡信息", centerLabel: true)]
    [LabelText("Width (X)")]
    public int width = 10;
    
    [BoxGroup("关卡信息")]
    [LabelText("Height (Y)")]
    public int height = 10;
    
    [HideInInspector]
    [SerializeReference]
    public List<LevelCell> cells = new List<LevelCell>();

    public LevelCell GetCell(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return null;
        int index = x + y * width;
        if (index < cells.Count) return cells[index];
        return null;
    }
    
#if UNITY_EDITOR
    
    [BoxGroup("关卡编辑")]
    [Button("初始化/重置关卡", ButtonSizes.Medium)]
    [GUIColor(1f, 0.8f, 0f)]
    public void ResetLevel()
    {
        cells = new List<LevelCell>(width * height);
        for (int i = 0; i < width * height; i++)
        {
            int x = i % width;
            int y = i / width;
            cells.Add(new LevelCell(x, y));
        }
        UnityEditor.EditorUtility.SetDirty(this);
    }
    
    [BoxGroup("关卡编辑")]
    [Button("打开关卡编辑器", ButtonSizes.Medium)]
    [GUIColor(0.2f, 1f, 0.5f)]
    private void OpenEditor()
    {
        // 动态调用 Editor 脚本，防止非黑名单打包报错
        System.Type type = System.Type.GetType("LevelEditorWindow, Assembly-CSharp-Editor");
        if (type != null)
        {
            var method = type.GetMethod("OpenWindow", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
            if (method != null)
            {
                method.Invoke(null, new object[] { this });
            }
        }
        else
        {
            Debug.LogError("未能找到 LevelEditorWindow 脚本！请确保编辑器脚本存放在 Editor 目录下。");
        }
    }

    [BoxGroup("关卡编辑")]
    [Button("检测关卡是否可行", ButtonSizes.Medium)]
    [GUIColor(1f, 0.4f, 0.4f)]
    public void ValidateLevel()
    {
        string errorMsg = ValidateLevelSilently();
        
        if (!string.IsNullOrEmpty(errorMsg))
        {
            UnityEditor.EditorUtility.DisplayDialog("检测未通过！预警：", errorMsg, "朕知道了");
        }
        else
        {
            UnityEditor.EditorUtility.DisplayDialog("检测通过", "当前关卡逻辑结构完好！", "朕知道了");
        }
    }
#endif

    /// <summary>
    /// 检测关卡设计的合理性，返回错误信息字符串（如果有的话）。
    /// </summary>
    public string ValidateLevelSilently()
    {
        int playerCount = 0;
        int boxCount = 0;
        int endCount = 0;
        List<ColorType> dyeAndBoxColors = new List<ColorType>();
        Dictionary<int, int> teleportPairs = new Dictionary<int, int>();

        foreach (var cell in cells)
        {
            if (cell.cellType == LevelCellType.Player) playerCount++;
            
            if (cell is ColoredCell colored)
            {
                if (cell.cellType == LevelCellType.Box) 
                {
                    boxCount++;
                    if (!dyeAndBoxColors.Contains(colored.color)) dyeAndBoxColors.Add(colored.color);
                }
                else if (cell.cellType == LevelCellType.DyePool)
                {
                    if (!dyeAndBoxColors.Contains(colored.color)) dyeAndBoxColors.Add(colored.color);
                }
                else if (cell.cellType == LevelCellType.EndPoint) endCount++;
            }
            else
            {
                // Fallback catch
                if (cell.cellType == LevelCellType.Box) boxCount++;
                if (cell.cellType == LevelCellType.EndPoint) endCount++;
            }
            
            if (cell.cellType == LevelCellType.Teleport && cell is TeleportCell tpCell)
            {
                teleportPairs.TryAdd(tpCell.teleportId, 0);
                teleportPairs[tpCell.teleportId]++;
            }
        }

        string errorMsg = "";
        
        if (playerCount != 1) errorMsg += $"- 玩家 (Player) 数量异常！当前有 {playerCount} 名玩家，游戏中只能有 1 名。\n";
        if (boxCount < endCount) errorMsg += $"- 箱子数量不足！当前有 {boxCount} 个箱子，但有 {endCount} 个终点，至少需要同等数量的箱子才能通关。\n";

        foreach (var pair in teleportPairs)
        {
            if (pair.Value != 2)
            {
                errorMsg += $"- 传送门配对异常：拥有代号 [{pair.Key}] 的传送门目前存在 {pair.Value} 个，必须强等于 2 个才能互传！\n";
            }
        }

        foreach (var cell in cells)
        {
            if (cell.cellType == LevelCellType.EndPoint && cell is ColoredCell colored)
            {
                if (colored.color == ColorType.None)
                {
                    errorMsg += $"- 场上有无色的终点！\n";
                }
                else
                {
                    if (!dyeAndBoxColors.Contains(colored.color))
                    {
                        errorMsg += $"- 无法通关：场上有 {colored.color} 颜色的终点，但没有任何同色箱子或同色染色池可供转换！\n";
                    }
                }
            }
        }

        return errorMsg;
    }
}
