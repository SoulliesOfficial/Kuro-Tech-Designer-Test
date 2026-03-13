using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceSurface : FloorElementBase
{
    public override bool OnEntityStepOn(EntityElementBase entity, CommandGroup group, ref Vector2Int currentSimulatedPos, Vector2Int direction)
    {
        return true; // 实体（箱子）保持当前的滑行向量继续滑动，直到脱离冰区或撞墙
    }
}
