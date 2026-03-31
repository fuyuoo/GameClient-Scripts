using System;
using HotFix_Project;
using UnityEngine;

public class ClassUtiles
{
    public class DynamicAsyncLoadParam
    {
        public GameAssetType GameAssetType;
        public string AssetPath;
        public Transform Parent;
        public Action<GameObject> Callback;

        public DynamicAsyncLoadParam(GameAssetType gameAssetType, string assetPath, Transform parent,
            Action<GameObject> callback)
        {
            this.GameAssetType = gameAssetType;
            this.AssetPath = assetPath;
            this.Parent = parent;
            this.Callback = callback;
        }
    }

    public struct DynamicUnLoadData
    {
        public GameAssetType GameAssetType;
        public GameObject Go;
        public string ABName;

        public void InitData(GameAssetType gameAssetType, string abName, GameObject go)
        {
            this.GameAssetType = gameAssetType;
            this.ABName = abName;
            this.Go = go;
        }
    }

    // public class AsyncCreateEffectData
    // {
    //     public Transform Parent;
    //
    //     public Action<UnityEngine.Object> Callback;
    //
    //     public void Init(Transform parent, Action<UnityEngine.Object> callback)
    //     {
    //         this.Parent = parent;
    //         this.Callback = callback;
    //     }
    // }
    //
    // public class AsyncCreateSceneEffectData
    // {
    //     public Transform Parent;
    //     public int EffectId;
    //     public string ABName;
    //     public object Obj;
    //     public Action<int, GameObject, object> Callback;
    //
    //     public void Init(Transform parent, int effectId, string abName, object mobject,
    //         System.Action<int, GameObject, object> callback)
    //     {
    //         this.Parent = parent;
    //         this.EffectId = effectId;
    //         this.ABName = abName;
    //         this.Obj = mobject;
    //         this.Callback = callback;
    //     }
    // }
}