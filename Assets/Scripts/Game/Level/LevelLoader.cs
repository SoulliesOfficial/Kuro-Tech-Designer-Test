using UnityEngine;
using Sirenix.OdinInspector;

public class LevelLoader : MonoBehaviour
{
    #region 数据与资源依赖
    
    public LevelData levelData;
    public LevelRuntimeCollection runtimeCollection;
    
    #endregion

    #region 生命周期
    private void Start()
    {
        if (levelData != null && GameManager.Instance != null)
        {
            GameManager.Instance.SetMapBounds(levelData.width, levelData.height);
        }
    }
    #endregion

    #region 核心关卡生成逻辑
    [Button("关卡生成", ButtonSizes.Medium)]
    [GUIColor(0.2f, 1f, 0.2f)]
    public void GenerateLevel()
    {
        if (levelData == null || levelData.cells == null)
        {
            Debug.LogError("无数据：Level Data为空！");
            return;
        }

#if UNITY_EDITOR
        string errorCheck = levelData.ValidateLevelSilently();
        if (!string.IsNullOrEmpty(errorCheck))
        {
            bool forceGenerate = UnityEditor.EditorUtility.DisplayDialog(
                "关卡加载拦截", 
                "当前地图未通过逻辑验证：\n\n" + errorCheck + "\n\n是否强行加载？（可能导致崩溃）", 
                "强行加载", 
                "取消");
            if (!forceGenerate) return;
        }
#endif

#if UNITY_EDITOR
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            UnityEditor.Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);
        }
#else
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
#endif
        
        for (int i = 0; i < levelData.cells.Count; i++)
        {
            var cell = levelData.cells[i];
            Vector3 pos = new Vector3(cell.x, 0, cell.y);
            
            GameObject prefab = runtimeCollection.GetPrefab(cell.cellType);
            if (prefab == null) 
            {
                Debug.LogWarning($"场景预装载失败：无法在 Runtime Collection 找到 {cell.cellType} 对应的预制件！");
                continue;
            }
            
            // 实体下面垫一块Path，保证视觉上不留空洞
            if (cell.cellType == LevelCellType.Player || cell.cellType == LevelCellType.Box)
            {
                GameObject pathPrefab = runtimeCollection.GetPrefab(LevelCellType.Path);
                InstantiatePrefab(pathPrefab, pos, "Path");
            }

            GameObject obj = InstantiatePrefab(prefab, pos, cell.cellType.ToString());
            
            if (cell is ColoredCell colored) //分类赋值属性
            {
                //如果有相似的属性，可以制作新接口进行处理（例如IColoredElement）
                IColoredElement coloredObj = obj.GetComponent<IColoredElement>();
                if (coloredObj != null)
                {
                    coloredObj.CurrentColor = colored.color;
                    coloredObj.VisualUpdateColor();
                }
            }
            else if (cell is TeleportCell tpCell)
            {
                if (cell.cellType == LevelCellType.Teleport)
                {
                    var tpScript = obj.GetComponent<TeleportPad>();
                    if (tpScript)
                    {
                        tpScript.SetID(tpCell.teleportId);
                        
                        foreach (Transform sibling in transform) //连接相同ID的两个传送门
                        {
                            if (sibling == obj.transform) continue;
                            var otherTp = sibling.GetComponent<TeleportPad>();
                            if (otherTp != null && otherTp.teleportID == tpCell.teleportId)
                            {
                                tpScript.linkedPad = otherTp;
                                otherTp.linkedPad = tpScript;
                                break;
                            }
                        }
                    }
                }
            }
        }
    }
    #endregion

    #region 实例化工具方法
    
    /// <summary>
    /// 用Unity Undo机制进行整体撤销
    /// </summary>
    private GameObject InstantiatePrefab(GameObject prefab, Vector3 pos, string baseName)
    {
        GameObject obj = null;
#if UNITY_EDITOR
        // 使用 PrefabUtility 保留实例跟 Prefab 的关联
        obj = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, this.transform);
        if (obj != null)
        {
            obj.transform.position = pos;
            obj.name = $"{baseName}_{pos.x}_{pos.z}";
            UnityEditor.Undo.RegisterCreatedObjectUndo(obj, "Create Level"); // Ctrl+Z 撤回生成大范围物件
        }
#else
        obj = Instantiate(prefab, pos, Quaternion.identity, transform);
        obj.name = $"{baseName}_{pos.x}_{pos.z}";
#endif
        return obj;
    }
    
    #endregion
}
