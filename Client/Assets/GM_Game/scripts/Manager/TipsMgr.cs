using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//管理所有的tips
public class TipsMgr : Singleton<TipsMgr>
{
    public void ShowSystemTips(string msg)
    {
        ResourceManager.Instance.LoadPrefabAsync("UI prefabs/TipsDialog/StystemTips", (GameObject go) =>
        {
            if (go == null) { return; }

            go.transform.SetParent(GameObject.Find("Canvas").transform);
            go.transform.localPosition = new Vector2(0, 160);
            go.transform.localScale = Vector3.one;

            SystemTips tips = go.GetComponent<SystemTips>();
            if (tips != null)
            {
                tips.RefreshUI(msg);
            }
        });
    }


    public void ShowBuyGoodsDialog(cfg.ItemInfo itemInfo)
    {
        ResourceManager.Instance.LoadPrefabAsync("UI prefabs/TipsDialog/Buydialog", (GameObject go) =>
        {
            if (go == null) { return; }

            go.SetParent(GameObject.Find("Canvas").transform);

            BuyDialog dialog = go.GetComponent<BuyDialog>();
            if (dialog != null)
            {
                dialog.init(itemInfo);
            }
        });
    }


    public void ShowItemTips(Vector3 mousePos, cfg.ItemInfo itemInfo)
    {
        if (itemInfo == null) { return; }
        string tipsPath = "";
        if (itemInfo.Type == 1)//根据物品类型显示不同的tips
        {
            //消耗品

            tipsPath = "UI prefabs/TipsDialog/DrugItemTips";
        }
        else if (itemInfo.Type >= 10)
        {
            //装备
            tipsPath = "UI prefabs/TipsDialog/EquipItemTips";
        }

        ResourceManager.Instance.LoadPrefabAsync(tipsPath, (GameObject go) =>
        {
            if (go == null) { return; }

            go.SetParent(GameObject.Find("Canvas").transform);

            RectTransform rectTrans = go.transform as RectTransform;

            Vector2 pos = UIRoot.Instance.ScreenPointToViewPoint(mousePos);

            if (mousePos.y > Screen.height / 2)//判断tips鼠标位置在屏幕上半部分还是下半部分，不然可能被盖住
            {
                pos.y -= rectTrans.rect.height / 2;
            }
            else
            {
                pos.y += rectTrans.rect.height / 2;
            }


            pos.x += rectTrans.rect.width / 2;

            rectTrans.anchoredPosition = pos;

            ItemTipsBase tips = go.GetComponent<ItemTipsBase>();
            if (tips != null)
            {
                tips.RefreshUI(itemInfo);
            }
        });
    }

    internal void CloseItemTips()
    {
        ItemTipsBase[] tipsArr = UIRoot.Instance._canvs.GetComponentsInChildren<ItemTipsBase>();
        if (tipsArr.Length > 0)
        {
            for (int i = 0; i < tipsArr.Length; i++)
            {
                GameObject.Destroy(tipsArr[i].gameObject);
            }
        }
    }
}
