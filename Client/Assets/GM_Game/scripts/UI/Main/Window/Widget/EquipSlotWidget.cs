using cfg;
using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipSlotWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    [SerializeField] private Image _imgtype;
    [SerializeField] private Image _imgIcon;
    [SerializeField] private Image _imgEnter;
    [SerializeField] private Image _imgFX;

    public RoleWearEquipSlot _roleWearEquipSlot;

    private ItemInfo _itemInfo;

    //放置事件
    public void OnDrop(PointerEventData eventData)
    {
        UIDragWidget dragWidget = eventData.pointerDrag.GetComponent<UIDragWidget>();
        if (dragWidget != null && dragWidget._dragType == DragType.KanpsackSlot)
        {
            knapesackSlotWidget knapesackSlot = dragWidget._deflutParent.GetComponent<knapesackSlotWidget>();
            if (knapesackSlot._itemInfo.Type == _roleWearEquipSlot.Type)
            {
                //可以装备提示,向服务端发送装备请求
                PutOnEquipReq req = new PutOnEquipReq()
                {
                    RoleId = Global.Instance.MRinfo.BaseInfo.RoleId,
                    WearQuipSlotNo = _roleWearEquipSlot.SlotNo,
                    KnapsackSlotNo = knapesackSlot._roleKnapsackSlot.SlotNo,

                };
                NetSocketMgr.Client.SendData(NetDefine.CMD_RolePutOnEquipCode, req.ToByteString());
            }

        }
    }

    //鼠标进入事件
    public void OnPointerEnter(PointerEventData eventData)
    {
        _imgEnter.gameObject.Show();
        _imgEnter.color = Color.black;
        if (eventData.pointerDrag)
        {
            UIDragWidget dragWidget = eventData.pointerDrag.GetComponent<UIDragWidget>();
            if (dragWidget != null && dragWidget._dragType == DragType.KanpsackSlot)
            {
                knapesackSlotWidget knapesackSlot = dragWidget._deflutParent.GetComponent<knapesackSlotWidget>();

                Color color = new Color(0.05088793f, 0.5220125f, 0.1070232f);
                if (knapesackSlot._itemInfo.Type != _roleWearEquipSlot.Type)
                {
                    color = Color.red;
                    //不可以装备提示

                }

                _imgtype.gameObject.Show();
                _imgtype.color = color;
            }
        }

        if (_itemInfo != null)
        {
            //显示物品信息tips
            TipsMgr.Instance.ShowItemTips(eventData.position, _itemInfo);
        }
    }
    //鼠标退出事件
    public void OnPointerExit(PointerEventData eventData)
    {
        _imgtype.gameObject.Show(false);
        _imgEnter.gameObject.Show(false);
        if (_itemInfo != null)
        {
            //显示物品信息tips
            TipsMgr.Instance.CloseItemTips();
        }
    }



    internal void RefreshUI(RoleWearEquipSlot roleWearEquipSlot)
    {
        _roleWearEquipSlot = roleWearEquipSlot;
        // 添加调试信息
        Debug.Log($"刷新装备槽: Type={roleWearEquipSlot.Type}, ItemId={roleWearEquipSlot.ItemId}");

        // 检查Image引用
        if (_imgIcon == null)
        {
            Debug.LogError("_imgIcon 引用为空！");
            return;
        }
        // 先隐藏，等加载完成再显示
        _imgIcon.gameObject.SetActive(false);
        //获取当前装备格子下物品数据
        _itemInfo = LubanMGR.Instance.GetItemInfoById(roleWearEquipSlot.ItemId);
        string iconPath = string.Empty;
        if (_itemInfo != null)
        {
            iconPath = _itemInfo.Icon;


            // 检查图标路径
            if (string.IsNullOrEmpty(iconPath))
            {

                iconPath = $"Icon/equip_icon_{roleWearEquipSlot.Type}";
            }

            //当前装备等级大于大于5级显示特效
            if (_itemInfo.Grade >= 5)
            {
                _imgFX.gameObject.SetActive(true);
            }
            else
            {
                _imgFX.gameObject.SetActive(false);
            }
        }
        else
        {
            _imgFX.gameObject.SetActive(false);
            iconPath = $"Icon/equip_icon_{roleWearEquipSlot.Type}";

        }

        // 确保 _imgIcon 引用有效
        if (_imgIcon == null)
        {

            return;
        }

        //设置装备类型图标
        ResourceManager.Instance.LoadSpriteAsync(iconPath, (Sprite sprite) =>
        {

            if (sprite == null)
            {

                return;
            }
            _imgIcon.sprite = sprite;
            _imgIcon.gameObject.SetActive(true);
        });

    }
}
