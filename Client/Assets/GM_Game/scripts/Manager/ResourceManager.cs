using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

public class ResourceManager : Singleton<ResourceManager>
{
    private Dictionary<string, AssetOperationHandle> _prefabDic = new Dictionary<string, AssetOperationHandle>();
    private Dictionary<string, AssetOperationHandle> _effectDic = new Dictionary<string, AssetOperationHandle>();
    private Dictionary<string, Sprite> _spirtDic = new Dictionary<string, Sprite>();
    //加载prefab
    public void LoadPrefabAsync(string path, Action<GameObject> callback)
    {
        if (_prefabDic.ContainsKey(path))
        {

            callback?.Invoke(_prefabDic[path].InstantiateSync());
        }
        else
        {
            Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}{path}")
           .Completed += (AssetOperationHandle handle) =>
           {
               GameObject go = handle.InstantiateSync();

               if (!_prefabDic.ContainsKey(path))
               {
                   _prefabDic.Add(path, handle);
               }

               callback?.Invoke(go);
           };
        }

    }

    //加载特效
    public void LoadEffectAsync(string path, Action<GameObject> callback)
    {
        if (_effectDic.ContainsKey(path))
        {
            callback?.Invoke(_effectDic[path].InstantiateSync());
        }
        else
        {
            Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.EffectPath}{path}")
           .Completed += (AssetOperationHandle handle) =>
           {
               GameObject go = handle.InstantiateSync();

               if (!_effectDic.ContainsKey(path))
               {
                   _effectDic.Add(path, handle);
               }

               callback?.Invoke(go);
           };
        }

    }

    //加载图片资源
    public void LoadSpriteAsync(string path, Action<Sprite> callback)
    {
        if (string.IsNullOrEmpty(path))
        {

            callback?.Invoke(null);
            return;
        }
        if (_spirtDic.ContainsKey(path))
        {

            callback?.Invoke(_spirtDic[path]);
        }
        else
        {

            Global.Instance.YooPackage.LoadAssetAsync<Sprite>($"{ConstDefine.SpritePath}{path}")
           .Completed += (AssetOperationHandle handle) =>
           {
               if (!handle.IsValid)
               {

                   callback?.Invoke(null);
                   return;
               }
               Sprite sprite = handle.GetAssetObject<Sprite>();
               if (sprite == null)
               {

                   callback?.Invoke(null);
                   return;
               }

               if (!_spirtDic.ContainsKey(path))
               {
                   _spirtDic.Add(path, sprite);
               }

               callback?.Invoke(sprite);
           };
        }

    }
}
