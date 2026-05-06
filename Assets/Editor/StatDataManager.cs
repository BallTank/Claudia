using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class CreateStatDataClass
{
    [MenuItem("Assets/Date/CloudData")]
    public static CloudData CreateStatData()
    {
        CloudData asset = ScriptableObject.CreateInstance<CloudData>();
        AssetDatabase.CreateAsset(asset, "Assets/Editor/Data/CloudData.asset");
        AssetDatabase.SaveAssets();
        return asset;
    }
    [MenuItem("Assets/Date/SubPlayerData")]
    public static SubPlayerData CreateSubPlayerData()
    {
        SubPlayerData asset = ScriptableObject.CreateInstance<SubPlayerData>();
        AssetDatabase.CreateAsset(asset, "Assets/Editor/Data/SubPlayerData.asset");
        AssetDatabase.SaveAssets();
        return asset;
    }
}
