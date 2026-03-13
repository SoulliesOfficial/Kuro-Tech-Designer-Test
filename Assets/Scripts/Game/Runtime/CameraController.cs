using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;
using SLSUtilities.General;

public class CameraController : Singleton<CameraController>
{
    [Title("旋转配置")]
    public float rotationDuration = 0.3f;
    private float _targetYRotation;

    [Title("缩放配置")]
    public float zoomSpeed = 0.5f;
    public float minScale = 0.4f;
    public float maxScale = 2.0f;
    public float zoomDuration = 0.2f;
    
    private void Start()
    {
        _targetYRotation = transform.eulerAngles.y;
    }

    /// <summary>
    /// 根据当前摄像机的旋转角度，计算一个相对于摄像机方向的二维向量。例如，如果摄像机旋转了90度，那么(1,0)会被转换为(0,-1)，以此类推。
    /// </summary>
    public Vector2Int GetRelativeDirection(Vector2Int baseDir)
    {
        int degrees = Mathf.RoundToInt(_targetYRotation) % 360;
        if (degrees < 0) degrees += 360;
        
        switch (degrees)
        {
            case 90:
                return new Vector2Int(baseDir.y, -baseDir.x);
            case 180:
                return new Vector2Int(-baseDir.x, -baseDir.y);
            case 270:
                return new Vector2Int(-baseDir.y, baseDir.x);
            default:
                return baseDir;
        }
    }

    private void Update()
    {
        if (GameManager.Instance.IsAnimating) return;
        
        if (Input.GetMouseButtonDown(0))
        {
            _targetYRotation -= 90f;
            transform.DORotate(new Vector3(0, _targetYRotation, 0), rotationDuration).Play();
        }
        else if (Input.GetMouseButtonDown(1))
        {
            _targetYRotation += 90f;
            transform.DORotate(new Vector3(0, _targetYRotation, 0), rotationDuration).Play();
        }
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float targetScale = transform.localScale.x - scroll * zoomSpeed;
            targetScale = Mathf.Clamp(targetScale, minScale, maxScale);
            transform.DOScale(targetScale, zoomDuration).Play();
        }
    }
}
