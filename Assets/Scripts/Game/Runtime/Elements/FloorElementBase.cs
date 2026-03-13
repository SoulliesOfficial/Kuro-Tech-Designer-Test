using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorElementBase : GridElementBase
{ 
    [SerializeField] protected GameObject floor;
    
    protected override void Initialize(Vector2Int startPos)
    {
        base.Initialize(startPos);
        GameManager.Instance.RegisterFloor(this);
    }

    /// <summary>
    /// 当任何实体跨入该地块网格时回调。
    /// </summary>
    /// <param name="entity">进入地块的实体（箱子，玩家等）</param>
    /// <param name="group">指令组</param>
    /// <param name="currentSimulatedPos">当前正在模拟的实体位置（不一定等于实体当前实际位置）</param>
    /// <param name="direction">当前正在进入的向量方向</param>
    /// <returns>如果对实体有后续移动（冰面对箱子的情况），返回 true 继续推动指令，没有下一步行动则返回 false</returns>
    public virtual bool OnEntityStepOn(EntityElementBase entity, CommandGroup group, ref Vector2Int currentSimulatedPos, Vector2Int direction)
    {
        return false;
    }
}
