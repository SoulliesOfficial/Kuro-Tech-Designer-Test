using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TeleportPad : FloorElementBase
{
    /// <summary>
    /// 关联的传送阵。
    /// </summary>
    public TeleportPad linkedPad;
    
    /// <summary>
    /// 传送阵ID，用于显示和调试。
    /// </summary>
    public int teleportID;
    [SerializeField] private TMP_Text idText;

    public void SetID(int id)
    {
        teleportID = id;
        idText.text = id.ToString();
    }

    public override bool OnEntityStepOn(EntityElementBase entity, CommandGroup group, ref Vector2Int currentSimulatedPos, Vector2Int direction)
    {
        if (linkedPad != null)
        {
            Vector2Int tpTarget = linkedPad.GridPosition;
            if (entity.CheckIsNoObstacle(tpTarget)) // 出口是否被堵住
            {
                group.Add(new Command.Teleport(entity, currentSimulatedPos, tpTarget));
                currentSimulatedPos = tpTarget; // 更新实体下一次演算坐标
            }
            else
            {
                Debug.Log($"<color=red>实体在 {currentSimulatedPos} 传送的目标位置 {tpTarget} 被挡住了</color>");
            }
        }
        return false;
    }
}
