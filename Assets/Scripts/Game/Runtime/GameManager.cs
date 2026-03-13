using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Sirenix.OdinInspector;
using SLSUtilities.General;

public class GameManager : Singleton<GameManager>
{
    #region 变量和属性

    [ShowInInspector, ReadOnly] private Dictionary<Vector2Int, EntityElementBase> _entityMap = new Dictionary<Vector2Int, EntityElementBase>(100);
    [ShowInInspector, ReadOnly] private Dictionary<Vector2Int, FloorElementBase> _floorMap = new Dictionary<Vector2Int, FloorElementBase>(100);

    /// <summary>
    /// 命令栈，用于记录玩家每轮操作的 CommandGroup，以支持撤销功能。每个 CommandGroup 代表一轮玩家操作中发生的所有命令。栈顶是最新的一轮操作。
    /// </summary>
    private Stack<CommandGroup> _commandStack = new Stack<CommandGroup>(150);

    [ShowInInspector, ReadOnly] public bool IsAnimating { get; private set; }


    [SerializeField] private GameObject gameClearText; //游戏完成提示

    #endregion

    #region 地图存取

    public int MapWidth { get; private set; } = 999;
    public int MapHeight { get; private set; } = 999;

    public void SetMapBounds(int w, int h)
    {
        MapWidth = w;
        MapHeight = h;
    }

    public bool IsInBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < MapWidth && pos.y >= 0 && pos.y < MapHeight;
    }

    public void RegisterEntity(EntityElementBase e) => _entityMap[e.GridPosition] = e;
    public void RegisterFloor(FloorElementBase f) => _floorMap[f.GridPosition] = f;

    public EntityElementBase GetEntityAt(Vector2Int pos) => _entityMap.GetValueOrDefault(pos);
    public FloorElementBase GetFloorAt(Vector2Int pos) => _floorMap.GetValueOrDefault(pos);

    /// <summary>
    /// 更新实体位置：更新 _entityMap 中的坐标映射关系，并同步更新实体自身的 GridPosition 属性。
    /// </summary>
    public void UpdateEntityPosition(EntityElementBase e, Vector2Int oldPos, Vector2Int newPos)
    {
        if (_entityMap.TryGetValue(oldPos, out EntityElementBase check) && check == e)
        {
            _entityMap.Remove(oldPos);
        }

        _entityMap[newPos] = e;
        e.SetGridPosition(newPos);
    }

    #endregion

    #region 时间轴动作

    /// <summary>
    /// 执行一轮操作
    /// </summary>
    /// <param name="turnGroup"></param>
    public void PlayCommandGroup(CommandGroup turnGroup)
    {
        if (!turnGroup.HasCommands) return;

        IsAnimating = true;
        turnGroup.ExecuteLogic(); //瞬时逻辑执行

#if UNITY_EDITOR
        List<string> cmdNames = turnGroup.GetAllCommandNames();
        string log = $"执行命令：{string.Join(" -> ", cmdNames)}";
        Debug.Log(log);
#endif

        Sequence seq = DOTween.Sequence(); //构建动画序列
        turnGroup.BuildSequence(seq);
        seq.OnComplete(() =>
        {
            IsAnimating = false;
            CheckWinCondition();
        });
        seq.Play();

        _commandStack.Push(turnGroup); //命令入栈
    }

    /// <summary>
    /// 撤销上一次操作
    /// </summary>
    public void Undo()
    {
        if (IsAnimating || _commandStack.Count == 0) return;

        IsAnimating = true;
        CommandGroup turnGroup = _commandStack.Pop(); //弹出最新的CommandGroup
        turnGroup.UndoLogic(); //瞬时撤销逻辑执行

#if UNITY_EDITOR
        List<string> cmdNames = turnGroup.GetAllCommandNames();
        string log = $"撤销命令：{string.Join(" -> ", cmdNames)}";
        Debug.Log(log);
#endif

        Sequence seq = DOTween.Sequence(); //构建动画序列
        turnGroup.BuildUndoSequence(seq);
        seq.OnComplete(() => IsAnimating = false);
        seq.Play();
    }

    #endregion

    #region 进度校检

    /// <summary>
    /// 检查胜利条件：当所有EndPoint上都有对应颜色的Box时，游戏胜利。
    /// </summary>
    private void CheckWinCondition()
    {
        int totalTargets = 0;
        int filledTargets = 0;

        foreach (var floor in _floorMap.Values)
        {
            if (floor is EndPoint endPoint)
            {
                totalTargets++;
                EntityElementBase entityOnTop = GetEntityAt(endPoint.GridPosition);
                if (entityOnTop is Box box)
                {
                    if (endPoint.CurrentColor == ColorType.None || endPoint.CurrentColor == box.CurrentColor)
                    {
                        Debug.Log($"<color=yellow>箱子正确入位！坐标：{endPoint.GridPosition}，剩余终点数：{totalTargets - filledTargets}。</color>");
                        filledTargets++;
                    }
                }
            }
        }

        if (totalTargets > 0 && totalTargets == filledTargets)
        {
            gameClearText.SetActive(true);
            Debug.Log("<color=green>所有终点都已被正确颜色的箱子占据！</color>");
        }
    }

    #endregion
}
