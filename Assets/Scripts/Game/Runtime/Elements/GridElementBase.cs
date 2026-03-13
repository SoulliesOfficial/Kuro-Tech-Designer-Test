using UnityEngine;
using Sirenix.OdinInspector;

public abstract class GridElementBase : MonoBehaviour
{
    [ShowInInspector, ReadOnly, PropertyOrder(-1)]
    public Vector2Int GridPosition { get; protected set; }
    
    private void Start()
    {
        Initialize(new Vector2Int((int)transform.position.x, (int)transform.position.z));
    }
    
    /// <summary>
    /// 初始化坐标并在 GameManager 中注册自己
    /// </summary>
    protected virtual void Initialize(Vector2Int startPos)
    {
        GridPosition = startPos;
        transform.position = new Vector3(startPos.x, 0, startPos.y); 
    }
    
    /// <summary>
    /// 仅更新逻辑坐标缓存，不涉及动画表现
    /// </summary>
    public virtual void SetGridPosition(Vector2Int newPos)
    {
        GridPosition = newPos;
    }
}