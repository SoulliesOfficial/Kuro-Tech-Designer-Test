using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class EndPoint : FloorElementBase, IColoredElement
{
    [ShowInInspector]
    [field: SerializeField] 
    public ColorType CurrentColor { get; set; }
    
    [SerializeField] private GameObject sphere;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    private MeshRenderer _sphereRenderer;

    protected override void Initialize(Vector2Int startPos)
    {
        base.Initialize(startPos);
        _sphereRenderer = sphere.GetComponent<MeshRenderer>();
        VisualUpdateColor();
    }

    public void VisualUpdateColor()
    {
        if (Application.isPlaying)
        {
            _sphereRenderer.material.SetColor(BaseColor, CurrentColor.ToColor());
        }
        else //Editor模式下使用PropertyBlock以免污染材质资源
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            _sphereRenderer.GetPropertyBlock(block);
            block.SetColor(BaseColor, CurrentColor.ToColor());
            _sphereRenderer.SetPropertyBlock(block);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        _sphereRenderer = sphere.GetComponent<MeshRenderer>();
        VisualUpdateColor();
    }
#endif
    
}