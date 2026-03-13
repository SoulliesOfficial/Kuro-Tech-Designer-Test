using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class Box : EntityElementBase, IColoredElement
{
    [ShowInInspector]
    [field: SerializeField] 
    public ColorType CurrentColor { get; set; }
    /// <summary>
    /// 当前正在推动这个箱子的实体（如果有的话）。
    /// </summary>
    private EntityElementBase _currentPusher;
    
    private MeshRenderer _cubeRenderer;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    protected override void Initialize(Vector2Int startPos)
    {
        base.Initialize(startPos);
        _cubeRenderer = model.GetComponent<MeshRenderer>();
        VisualUpdateColor(CurrentColor);
    }

    #region 视觉颜色处理

    public void VisualUpdateColor()
    {
        VisualUpdateColor(CurrentColor);
    }
    
    public void VisualUpdateColor(ColorType colorType)
    {
        Color color = colorType.ToColor();
        
        if (Application.isPlaying && colorType != ColorType.None)
        {
            Debug.Log($"<color=cyan>箱子在 {GridPosition} 的颜色变成了 {colorType}</color>");
        }
        
        if (Application.isPlaying)
        {
            _cubeRenderer.material.SetColor(BaseColor, color);
        }
        else
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            _cubeRenderer.GetPropertyBlock(block);
            block.SetColor(BaseColor, color);
            _cubeRenderer.SetPropertyBlock(block);
        }
    }

    #endregion

    #region 移动演算
    
    public override bool CheckIsNoObstacle(Vector2Int pos)
    {
        if (!GameManager.Instance.IsInBounds(pos)) return false;
        EntityElementBase obstacle = GameManager.Instance.GetEntityAt(pos);
        if (obstacle == null) return true;
        if (obstacle == this) return true; // 自我判定视为无障碍
        if (_currentPusher != null && obstacle == _currentPusher) return true; // 不阻挡推自己的人（处理间距1格的传送门，玩家在中间的情况）
        return false;
    }
    
    /// <summary>
    /// 让箱子尝试向指定方向滑行，直到撞墙或机关反应停下。
    /// </summary>
    /// <param name="direction">推动方向</param>
    /// <param name="group">命令组（用于记录连环位移的每一步）</param>
    /// <param name="pusher">推动这个箱子的实体（如果有的话）</param>
    /// <returns>是否发生了位移</returns>
    public bool TrySlide(Vector2Int direction, CommandGroup group, EntityElementBase pusher = null)
    {
        this._currentPusher = pusher;
        Vector2Int currentSimulatedPos = GridPosition;
        bool continueSliding = true;

        while (continueSliding) // 处理连滑或单次
        {
            Vector2Int nextPos = currentSimulatedPos + direction;
            
            if (!CheckIsNoObstacle(nextPos)) break; //如果撞到其它实体，滑行停止。
            
            group.Add(new Command.Move(this, currentSimulatedPos, nextPos));
            currentSimulatedPos = nextPos;
            
            FloorElementBase floor = GameManager.Instance.GetFloorAt(currentSimulatedPos);
            continueSliding = floor != null && floor.OnEntityStepOn(this, group, ref currentSimulatedPos, direction);
            // 由地板决定是否继续滑行（冰面就继续，普通地板就停下） 。
            // 如果无地板，也停下（如果需要处理出界，可以再添加处理代码）
        }
        
        this._currentPusher = null;
        return currentSimulatedPos != GridPosition; // 只要模拟位置偏离了起点，则说明能推得动。
    }
    
    #endregion

#if UNITY_EDITOR
    private void OnValidate()
    {
        _cubeRenderer = model.GetComponent<MeshRenderer>();
        VisualUpdateColor(CurrentColor);
    }
#endif
}