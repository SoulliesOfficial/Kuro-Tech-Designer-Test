using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityElementBase : GridElementBase
{
    [SerializeField] protected GameObject model;

    protected override void Initialize(Vector2Int startPos)
    {
        base.Initialize(startPos);
        GameManager.Instance.RegisterEntity(this);
    }

    /// <summary>
    /// 碰撞检测，检测落点（如传送阵）是否被占用或越界。
    /// </summary>
    public virtual bool CheckIsNoObstacle(Vector2Int pos)
    {
        if (!GameManager.Instance.IsInBounds(pos)) return false;
        EntityElementBase obstacle = GameManager.Instance.GetEntityAt(pos);
        return obstacle == null || obstacle == this;
    }
}