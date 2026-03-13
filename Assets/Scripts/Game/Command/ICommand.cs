using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening; // 务必引入 DOTween

/// <summary>
/// Command 接口定义了一个游戏逻辑命令的基本结构，包括执行逻辑、撤销逻辑，以及生成对应动画的接口。
/// </summary>
public interface ICommand
{
    /// <summary>
    /// 该命令作用的目标实体，供外侧 CommandGroup 进行时间轴动画生成时的分组依据
    /// </summary>
    EntityElementBase TargetEntity { get; }
    
    /// <summary>
    /// 执行命令
    /// </summary>
    void ExecuteLogic();
    
    /// <summary>
    /// 撤销命令
    /// </summary>
    void UndoLogic();
    
    /// <summary>
    /// 将该命令对应的DoTween.Sequence动画添加到时间轴中，并返回动画持续时间
    /// </summary>
    float AppendToSequence(Sequence seq, float startTime);
    
    /// <summary>
    /// 将该命令对应的DoTween.Sequence动画添加到时间轴中，并返回动画持续时间（逆向动画）
    /// </summary>
    float AppendUndoSequence(Sequence seq, float startTime);
}

/// <summary>
/// CommandGroup 是一个命令集合，代表一轮玩家操作中发生的所有命令。它提供了执行所有命令、撤销所有命令，以及生成对应动画的接口。
/// </summary>
public class CommandGroup
{
    private readonly List<ICommand> _commands = new List<ICommand>(10);

    public bool HasCommands => _commands.Count > 0;
    public void Add(ICommand cmd) => _commands.Add(cmd);
    public List<string> GetAllCommandNames() => 
        _commands.Select(cmd => cmd.GetType().Name + "(" + cmd.TargetEntity.GetType().Name + ")").ToList();

    /// <summary>
    /// 执行所有命令（瞬时逻辑），正序执行
    /// </summary>
    public void ExecuteLogic()
    {
        for (int i = 0; i < _commands.Count; i++)
        {
            _commands[i].ExecuteLogic();
        }
    }
    
    /// <summary>
    /// 执行所有撤销命令（瞬时逻辑），逆序执行
    /// </summary>
    public void UndoLogic()
    {
        for (int i = _commands.Count - 1; i >= 0; i--)
        {
            _commands[i].UndoLogic();
        }
    }

    /// <summary>
    /// 将所有命令对应的动画添加到时间轴中，正序执行，并返回最长的动画持续时间（即整个 CommandGroup 的动画时长）
    /// </summary>
    public float BuildSequence(Sequence groupSeq)
    {
        var timeTracker = new Dictionary<EntityElementBase, float>();
        float maxTime = 0f;

        for (int i = 0; i < _commands.Count; i++)
        {
            var entity = _commands[i].TargetEntity;
            float startTime = timeTracker.GetValueOrDefault(entity, 0f);
            float duration = _commands[i].AppendToSequence(groupSeq, startTime);
            timeTracker[entity] = startTime + duration;
            maxTime = Mathf.Max(maxTime, timeTracker[entity]);
        }
        return maxTime;
    }

    /// <summary>
    /// 将所有命令对应的动画添加到时间轴中，逆序执行，并返回最长的动画持续时间（即整个 CommandGroup 的动画时长）
    /// </summary>
    public float BuildUndoSequence(Sequence groupSeq)
    {
        var timeTracker = new Dictionary<EntityElementBase, float>();
        float maxTime = 0f;

        // 【逆向动画】同样需要按照逻辑命令的逆序生成补间动画！
        for (int i = _commands.Count - 1; i >= 0; i--)
        {
            var entity = _commands[i].TargetEntity;
            float startTime = timeTracker.GetValueOrDefault(entity, 0f);
            float duration = _commands[i].AppendUndoSequence(groupSeq, startTime);
            timeTracker[entity] = startTime + duration;
            maxTime = Mathf.Max(maxTime, timeTracker[entity]);
        }
        return maxTime;
    }
}
