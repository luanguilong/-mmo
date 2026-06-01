using cfg;
using Google.Protobuf;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using YooAsset;

//背包模块
//背包window和slot ui 背包window的拖拽，物品的交换功能

public class KnapsackWindow : WindowBase, IDragHandler
{
    [SerializeField, Header("背包slot的父组件")] private Transform _content;
    [SerializeField, Header("金币")] private TMP_Text _texGold;
    [SerializeField, Header("魂石")] private TMP_Text _texLs;

    private RectTransform _rectTransform;
    private Dictionary<int, knapesackSlotWidget> _slotDic = new Dictionary<int, knapesackSlotWidget>();//当前角色所有的格子对象
    private RepeatedField<RoleKnapsackSlot> _roleKnapsackSlotlst;//背包槽位数据列表

    public override void InitWindow()
    {
        _rectTransform = transform as RectTransform;
        //金币和魂石数量
        MainRoleInfo mrInfo = Global.Instance.MRinfo;
        if (mrInfo != null)
        {
            _texGold.SetText($"{mrInfo.Money}");
            _texLs.SetText($"{0}");
        }
    }

    private void AddItemSlot(RepeatedField<RoleKnapsackSlot> roleKnapsackSlotlst)
    {
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/knapesackSlotWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                for (int i = 0; i < roleKnapsackSlotlst.Count; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null)
                    {
                        return;
                    }

                    go.SetParent(_content);

                    knapesackSlotWidget widget = go.GetComponent<knapesackSlotWidget>();

                    if (widget != null)
                    {
                        _slotDic.Add(i, widget);
                        widget.RefreshUI(roleKnapsackSlotlst[i]);
                    }
                }
            };
    }

    //刷新ui
    public override void RefreshUI(object obj)
    {
        RepeatedField<RoleKnapsackSlot> roleKnapsackSlotlst = obj as RepeatedField<RoleKnapsackSlot>;
        if (roleKnapsackSlotlst != null)
        {
            _roleKnapsackSlotlst = roleKnapsackSlotlst;
            AddItemSlot(roleKnapsackSlotlst);
        }
    }

    //拖拽的事件
    public void OnDrag(PointerEventData eventData)
    {
        //PointerEventData 鼠标指针相关的数据

        //eventData.delta 鼠标指针的偏移
        _rectTransform.anchoredPosition += eventData.delta;
    }
    //更新当前背包槽位的UI
    internal void UpdateKnapsackSlot(RoleKnapsackSlot knapsackSlot)
    {
        if (knapsackSlot != null && _slotDic.ContainsKey(knapsackSlot.SlotNo))
        {
            _roleKnapsackSlotlst[knapsackSlot.SlotNo] = knapsackSlot;
            _slotDic[knapsackSlot.SlotNo].RefreshUI(knapsackSlot);
        }
    }
    //整理按钮的点击事件
    public void OnClearUpBtnClicked()
    {
        //向服务端发送整理背包请求
        KnapsackClearUpReq req = new KnapsackClearUpReq()
        {
            RoleId = Global.Instance.MRinfo.BaseInfo.RoleId,
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_RoleKnapsackClearUpCode, req.ToByteString());
    }
    //所有类型按钮
    public void OnAllBtnClicked()
    {
        for (int i = 0; i < _roleKnapsackSlotlst.Count; i++)
        {
            _slotDic[_roleKnapsackSlotlst[i].SlotNo].RefreshUI(_roleKnapsackSlotlst[i]);
        }

    }
    //装备类型按钮
    public void OnEquipBtnClicked()
    {
        List<RoleKnapsackSlot> equipLst = new List<RoleKnapsackSlot>();
        int index = 0;
        for (int i = 0; i < _roleKnapsackSlotlst.Count; i++)
        {
            RoleKnapsackSlot currSlot = _roleKnapsackSlotlst[i];
            if (currSlot.Count > 0)
            {
                //隐藏所有背包格子
                _slotDic[currSlot.SlotNo].RefreshUI(new RoleKnapsackSlot()
                {
                    Count = 0,
                    ItemId = 0,
                });
                //获取物品配置表数据
                ItemInfo currItem = LubanMGR.Instance.GetItemInfoById(currSlot.ItemId);
                if (currItem != null && currItem.Type >= 10)//所有的装备类型
                {
                    //_slotDic[index].RefreshUI(currSlot);
                    RoleKnapsackSlot temSlot = new RoleKnapsackSlot()
                    {
                        SlotNo = index,
                        Count = currSlot.Count,
                        ItemId = currSlot.ItemId,
                    };
                    equipLst.Add(temSlot);
                    index++;
                }
            }
        }
        //通过物品等级排序
        SortByGrade(equipLst);
    }

    //药品类型按钮
    public void OnDrugBtnClicked()
    {
        List<RoleKnapsackSlot> drugLst = new List<RoleKnapsackSlot>();
        int index = 0;
        for (int i = 0; i < _roleKnapsackSlotlst.Count; i++)
        {
            RoleKnapsackSlot currSlot = _roleKnapsackSlotlst[i];
            if (currSlot.Count > 0)
            {
                //隐藏该slot
                _slotDic[currSlot.SlotNo].RefreshUI(new RoleKnapsackSlot()
                {
                    Count = 0,
                    ItemId = 0,
                });
                //获取物品配置表数据
                ItemInfo currItem = LubanMGR.Instance.GetItemInfoById(currSlot.ItemId);
                if (currItem != null && currItem.Type == 1)//所有的药品类型
                {
                    //_slotDic[index].RefreshUI(currSlot);
                    RoleKnapsackSlot temSlot = new RoleKnapsackSlot()
                    {
                        SlotNo = index,
                        Count = currSlot.Count,
                        ItemId = currSlot.ItemId,
                    };
                    drugLst.Add(temSlot);
                    index++;
                }
            }
        }

        //通过物品等级排序
        SortByGrade(drugLst);
    }
    //通过物品等级排序
    private void SortByGrade(List<RoleKnapsackSlot> lst)
    {
        for (int i = 0; i < lst.Count; i++)
        {
            RoleKnapsackSlot currSlot = lst[i];
            for (int j = i + 1; j < lst.Count; j++)
            {
                RoleKnapsackSlot compareSlot = lst[j];
                //获取物品数据，进行排序
                ItemInfo currItem = LubanMGR.Instance.GetItemInfoById(currSlot.ItemId);
                ItemInfo compareItem = LubanMGR.Instance.GetItemInfoById(compareSlot.ItemId);
                if (currItem != null && compareItem != null)
                {
                    //不用第三个变量交换两个位置的数据
                    if (currItem.Grade < compareItem.Grade)
                    {
                        currSlot.Count += compareSlot.Count;
                        currSlot.ItemId += compareSlot.ItemId;

                        compareSlot.Count = currSlot.Count - compareSlot.Count;
                        compareSlot.ItemId = currSlot.ItemId - compareSlot.ItemId;

                        currSlot.Count = currSlot.Count - compareSlot.Count;
                        currSlot.ItemId = currSlot.ItemId - compareSlot.ItemId;
                    }
                }
            }
            //刷新UI
            _slotDic[currSlot.SlotNo].RefreshUI(currSlot);
        }
    }
}
