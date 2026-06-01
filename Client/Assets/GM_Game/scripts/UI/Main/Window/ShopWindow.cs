using cfg;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

public class ShopWindow : WindowBase
{
    [SerializeField, Header("商品列表父组件")] private Transform _content;



    public override void RefreshUI(object obj)
    {
        NpcInfo npcInfo = obj as NpcInfo;
        if (npcInfo != null)
        {
            string[] itemArr = npcInfo.ItemList.Split('_');
            if (itemArr != null && itemArr.Length > 0)
            {
                //生成商品item
                AddGoodsItem(itemArr);
            }

        }
    }

    //添加商品
    private void AddGoodsItem(string[] itemArr)
    {
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/GoodsItemWidget")
            .Completed += (AssetOperationHandle handle) =>
            {

                for (int i = 0; i < itemArr.Length; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    go.SetParent(_content);

                    GoodItemWidget widget = go.GetComponent<GoodItemWidget>();
                    if (widget != null)
                    {
                        widget.RefreshUI(int.Parse(itemArr[i]));
                    }
                }
            };
    }
}
