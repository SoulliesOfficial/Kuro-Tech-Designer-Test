using UnityEngine;
using DG.Tweening;

public static partial class Command
{
    public class Move : ICommand
    {
        public EntityElementBase TargetEntity { get; }
        private Vector2Int _from, _to;

        public Move(EntityElementBase e, Vector2Int from, Vector2Int to)
        {
            TargetEntity = e;
            _from = from;
            _to = to;
        }

        public void ExecuteLogic() => GameManager.Instance.UpdateEntityPosition(TargetEntity, _from, _to);
        public void UndoLogic() => GameManager.Instance.UpdateEntityPosition(TargetEntity, _to, _from);

        public float AppendToSequence(Sequence seq, float startTime)
        {
            float duration = 0.15f;
            seq.Insert(startTime, TargetEntity.transform.DOMove(new Vector3(_to.x, 0, _to.y), duration));
            return duration;
        }

        public float AppendUndoSequence(Sequence seq, float startTime)
        {
            float duration = 0.15f;
            seq.Insert(startTime, TargetEntity.transform.DOMove(new Vector3(_from.x, 0, _from.y), duration));
            return duration;
        }
    }
}


