using System;
using UnityEditor;
using UnityEngine;

public class CreateAssetBundle 
{
   [MenuItem("Assets/Create Asset Bundle")]
   
   private static void BuildAllAssetBundles()
    {
        string assetBundleDirectoryPath = Application.dataPath + "/Editor/AssetBundles";
        try
        {
            BuildPipeline.BuildAssetBundles(assetBundleDirectoryPath, BuildAssetBundleOptions.None, EditorUserBuildSettings.activeBuildTarget);
        }
        catch(Exception e)
        {
            Debug.LogError(e);
        }
    }
}
