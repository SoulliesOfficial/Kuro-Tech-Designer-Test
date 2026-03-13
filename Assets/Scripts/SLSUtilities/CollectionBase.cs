using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SLSUtilities.General
{
    public class CollectionBase<T> : SerializedScriptableObject where T : SerializedScriptableObject
    {
        private static T _instance;
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
#if UNITY_EDITOR
                    string[] guids = UnityEditor.AssetDatabase.FindAssets("t:" + typeof(T).Name);
                    if (guids.Length > 0)
                    {
                        string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
                        _instance = UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
                    }
#else
                    _instance = Resources.Load<T>(typeof(T).Name);
#endif
                }
                return _instance;
            }
        }
    }
}