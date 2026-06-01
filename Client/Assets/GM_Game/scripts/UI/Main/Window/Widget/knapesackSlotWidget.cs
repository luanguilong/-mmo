using cfg;
using Google.Protobuf;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class knapesackSlotWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler, IPointerClickHandler
{
    [SerializeField, Header("物品图标")] private Image _imgIcon;
    [SerializeField, Header("物品数量")] private TMP_Text _texCount;
    [SerializeField, Header("鼠标进入的效果")] private Image _imgEnter;
    [SerializeField, Header("物品特效")] private Image _imgFX;

    //物品数据
    public ItemInfo _itemInfo;
    //物品数量
    private int _count;

    //当前背包格式数据
    public RoleKnapsackSlot _roleKnapsackSlot;

    //放置事件
    public void OnDrop(PointerEventData eventData)
    {
        UIDragWidget dragWidget = eventData.pointerDrag.GetComponent<UIDragWidget>();
        if (dragWidget != null)
        {
            if (dragWidget._dragType == DragType.KanpsackSlot)//拖拽的是背包slot
            {
                //获取拖拽的背包slot数据
                knapesackSlotWidget dragslot = dragWidget._deflutParent.GetComponent<knapesackSlotWidget>();

                //交换数据  服务端处理
                knapsackSlotMoveReq req = new knapsackSlotMoveReq()
                {
                    RoleId = Global.Instance.MRinfo.BaseInfo.RoleId,
                    DragSlotNo = dragslot._roleKnapsackSlot.SlotNo,
                    TargetSlotNo = _roleKnapsackSlot.SlotNo,
                };
                NetSocketMgr.Client.SendData(NetDefine.CMD_RoleKnapsackSlotMoveCode, req.ToByteString());
            }
            else if (dragWidget._dragType == DragType.EquipSlot)//拖拽的是装备slot,卸载装备
            {
                //获取拖拽的装备slot数据
                EquipSlotWidget dragslot = dragWidget._deflutParent.GetComponent<EquipSlotWidget>();
                UnloadEquipReq req = new UnloadEquipReq()
                {
                    RoleId = Global.Instance.MRinfo.BaseInfo.RoleId,
                    WearQuipSlotNo = dragslot._roleWearEquipSlot.SlotNo,
                    KnapsackSlotNo = _roleKnapsackSlot.SlotNo,
                };
                NetSocketMgr.Client.SendData(NetDefine.CMD_RoleUnloadEquipCode, req.ToByteString());
            }
        }
    }
    //鼠标点击事件
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            //物品拆分

            //判断是否叠加
            if (_itemInfo.BCanBeStacked == 0)
            {
                TipsMgr.Instance.ShowSystemTips("该物品不可拆分");
                return;
            }

            //当前数量是否大于1
            if (_count <= 1)
            {
                TipsMgr.Instance.ShowSystemTips("该物品数量不足，无法拆分");
                return;
            }

            //向服务器 发送拆分请求
            knapsackItemSplitReq req = new knapsackItemSplitReq()
            {
                RoleId = Global.Instance.MRinfo.BaseInfo.RoleId,
                SlotNo = _roleKnapsackSlot.SlotNo,
            };
            NetSocketMgr.Client.SendData(NetDefine.CMD_RoleKnapsackItemSplitCode, req.ToByteString());
        }
    }

    //鼠标进入事件
    public void OnPointerEnter(PointerEventData eventData)
    {
        _imgEnter.gameObject.Show();

        //模拟
        if (_count > 0)
        {
            TipsMgr.Instance.ShowItemTips(eventData.position, _itemInfo);
        }
    }


    //鼠标离开事件
    public void OnPointerExit(PointerEventData eventData)
    {
        _imgEnter.gameObject.Show(false);

        TipsMgr.Instance.CloseItemTips();
    }


    public void RefreshUI(RoleKnapsackSlot roleKnapsackSlot)
    {
        _roleKnapsackSlot = roleKnapsackSlot;
        if (roleKnapsackSlot != null)
        {
            _count = roleKnapsackSlot.Count;
            if (_count > 0)
            {
                //显示物品icon 和数量
                _imgIcon.gameObject.Show();
                _texCount.gameObject.Show();

                _texCount.SetText($"{_count}");

                _itemInfo = LubanMGR.Instance.GetItemInfoById(roleKnapsackSlot.ItemId);
                if (_itemInfo != null)
                {
                    ResourceManager.Instance.LoadSpriteAsync(_itemInfo.Icon, (Sprite Sprite) =>
                    {
                        if (Sprite == null) { return; }
                        _imgIcon.sprite = Sprite;

                    });

                }

            }
            else
            {
                _imgIcon.gameObject.Show(false);
                _texCount.gameObject.Show(false);
            }
        }
    }
}
