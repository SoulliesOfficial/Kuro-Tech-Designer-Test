using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using SLSUtilities.General;

[CreateAssetMenu(fileName = "LevelRuntimeCollection", menuName = "Sokoban/Level Runtime Collection")]
public class LevelRuntimeCollection : CollectionBase<LevelRuntimeCollection>
{
    [Title("运行时预制体映射")]
    [DictionaryDrawerSettings(KeyLabel = "Cell Type", ValueLabel = "Runtime Prefab")]
    public Dictionary<LevelCellType, GameObject> prefabMap = new Dictionary<LevelCellType, GameObject>();
    
    public GameObject GetPrefab(LevelCellType type)
    {
        if (prefabMap != null && prefabMap.TryGetValue(type, out var prefab)) return prefab;
        return null;
    }
}
