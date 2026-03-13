using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public static partial class Command
{
    public class Dye : ICommand
    {
        public EntityElementBase TargetEntity { get; }
        
        private readonly Box _box;
        private readonly ColorType _oldColor, _newColor;

        public Dye(Box box, ColorType oldColor, ColorType newColor)
        {
            TargetEntity = box;
            _box = box;
            _oldColor = oldColor;
            _newColor = newColor;
        }

        public void ExecuteLogic() { _box.CurrentColor = _newColor; }
        public void UndoLogic() { _box.CurrentColor = _oldColor; }

        public float AppendToSequence(Sequence seq, float startTime)
        {
            seq.InsertCallback(startTime, () => _box.VisualUpdateColor(_newColor));
            return 0f;
        }

        public float AppendUndoSequence(Sequence seq, float startTime)
        {
            seq.InsertCallback(startTime, () => _box.VisualUpdateColor(_oldColor));
            return 0f;
        }
    }
}