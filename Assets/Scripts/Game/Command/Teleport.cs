using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public static partial class Command
{
    public class Teleport : ICommand
    {
        public EntityElementBase TargetEntity { get; }
        private Vector2Int _from, _to;

        public Teleport(EntityElementBase e, Vector2Int fromPos, Vector2Int toPos)
        {
            TargetEntity = e;
            _from = fromPos;
            _to = toPos;
        }

        public void ExecuteLogic() => GameManager.Instance.UpdateEntityPosition(TargetEntity, _from, _to);
        public void UndoLogic() => GameManager.Instance.UpdateEntityPosition(TargetEntity, _to, _from);

        public float AppendToSequence(Sequence seq, float startTime)
        {
            seq.InsertCallback(startTime, () => TargetEntity.transform.position = new Vector3(_to.x, 0, _to.y));
            return 0f;
        }

        public float AppendUndoSequence(Sequence seq, float startTime)
        {
            seq.InsertCallback(startTime, () => TargetEntity.transform.position = new Vector3(_from.x, 0, _from.y));
            return 0f;
        }
    }
}