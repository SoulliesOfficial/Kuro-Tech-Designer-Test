using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class DyePool : FloorElementBase, IColoredElement
{
    [ShowInInspector]
    [field: SerializeField] 
    public ColorType CurrentColor { get; set; }
    
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private MeshRenderer _floorRenderer;
    
    protected override void Initialize(Vector2Int startPos)
    {
        base.Initialize(startPos);
        _floorRenderer = floor.GetComponent<MeshRenderer>();
        VisualUpdateColor();
    }

    

    public void VisualUpdateColor()
    {
        if (Application.isPlaying)
        {
            _floorRenderer.material.SetColor(BaseColor, CurrentColor.ToColor());
        }
        else
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            _floorRenderer.GetPropertyBlock(block);
            block.SetColor(BaseColor, CurrentColor.ToColor());
            _floorRenderer.SetPropertyBlock(block);
        }
    }
    
    public override bool OnEntityStepOn(EntityElementBase entity, CommandGroup group, ref Vector2Int currentSimulatedPos, Vector2Int direction)
    {
        // 只有当经过此染池的实体是箱子，并且处于异色状态时，才会发生重绘指令
        if (entity is Box box && box.CurrentColor != this.CurrentColor)
        {
            group.Add(new Command.Dye(box, box.CurrentColor, this.CurrentColor));
            box.CurrentColor = this.CurrentColor; // 更新发生变化的当前颜色
        }
        return false;
    }
    
#if UNITY_EDITOR
    private void OnValidate()
    {
        _floorRenderer = floor.GetComponent<MeshRenderer>();
        VisualUpdateColor();
    }
#endif
}