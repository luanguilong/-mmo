using cfg;
using Google.Protobuf;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BuyDialog : MonoBehaviour
{

    [SerializeField, Header("购买数量")] private TMP_InputField _inputField;

    private ItemInfo _itemInfo;
    public void init(cfg.ItemInfo itemInfo)
    {
        _itemInfo = itemInfo;
    }
    public void OnCancelBtnClicked()
    {
        Destroy(gameObject);
    }

    public void OnConfirmBtnClicked()
    {
        int count = int.Parse(_inputField.text);
        //确认数量
        if (count <= 0)
        {
            TipsMgr.Instance.ShowSystemTips("购买数量不能小于1");
            return;
        }
        //判断钱够不够
        MainRoleInfo mrinfo = Global.Instance.MRinfo;
        if (mrinfo.Money < _itemInfo.Price * count)
        {
            TipsMgr.Instance.ShowSystemTips("钱不够，无法购买");
            return;
        }

        //服务端验证
        Debug.Log($"向服务端发送购买物品请求，物品id：{_itemInfo.Id},名称{_itemInfo.Name}，数量：{count}  ");

        RoleBuyItemReq req = new RoleBuyItemReq()
        {
            RoleId = mrinfo.BaseInfo.RoleId,
            ItemId = _itemInfo.Id,
            Count = count,

        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_RoleBuyItemCode, req.ToByteString());
        Destroy(gameObject);
    }
}
