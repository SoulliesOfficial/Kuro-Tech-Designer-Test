using UnityEngine;
using DG.Tweening;

public class Wall : EntityElementBase
{
    private MeshRenderer modelRenderer;
    private bool _isTransparent = false;

    protected override void Initialize(Vector2Int startPos)
    {
        base.Initialize(startPos);
        modelRenderer = model.GetComponent<MeshRenderer>();
        _isTransparent = false;
    }

    private void Update()
    {
        if (Player.Instance == null) return;
        
        // 当Wall和玩家相邻的时候 (距离1或者对角线也算贴合，所以截取 1.5f 极限值)
        float dist = Vector2.Distance(GridPosition, Player.Instance.GridPosition);
        bool shouldBeTransparent = dist <= 1.5f;

        if (shouldBeTransparent && !_isTransparent)
        {
            _isTransparent = true;
            FadeMaterials(0.25f, 0.3f);
        }
        else if (!shouldBeTransparent && _isTransparent)
        {
            _isTransparent = false;
            FadeMaterials(1f, 0.3f);
        }
    }

    private void FadeMaterials(float targetAlpha, float duration)
    {
        modelRenderer.material.DOFade(targetAlpha, "_BaseColor", duration).Play();
    }
}