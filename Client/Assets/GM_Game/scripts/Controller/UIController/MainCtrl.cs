using cfg;
using Google.Protobuf;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**
 * Title:主城场景 UI 控制器
 * Description:
 */
public class MainCtrl : CtrlBase
{
    private MainView _mainView;
    public MainCtrl(UIbase view) : base(view)
    {
        _mainView = view as MainView;
        _mainView.InitView();

        RegistConmmand();
    }

    private void RegistConmmand()
    {
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleSkillInfoCode, OnRoleSkillInfoHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleKnapsackInfoCode, OnRoleKnapsackInfoHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleWearEquipInfoCode, OnRoleWearEquipInfoHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleBuyItemCode, OnRoleBuyItemHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleKnapsackSlotMoveCode, OnRoleKnapsackSlotMoveHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleKnapsackItemSplitCode, OnRoleKnapsackSlotMoveHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleKnapsackClearUpCode, OnRoleKnapsackSlotMoveHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RolePutOnEquipCode, OnRolePutOnEquipHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RoleUnloadEquipCode, OnRoleUnloadEquipHandle);

    }

    public void UPdateRoleInfo()
    {
        _mainView.UPdataRoleInfo();
        _mainView.UPdataRoleAttr();
    }

    /// <summary>
    /// 卸下装备返回处理
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleUnloadEquipHandle(ByteString data)
    {
        UnloadEquipRet ret = UnloadEquipRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnRoleUnloadEquipHandle::" + ret.ToString());
            // 更新角色背包相关 UI
            _mainView.UpdateRoleKnapsackSlot(ret.KnapsackSlot);
            // 更新角色属性窗口中的装备格子
            _mainView.UpdataRoleWearEquipSlot(ret.WearEquipSlot);
            // 更新角色基础信息并刷新 UI
            ApplyMainRoleBaseInfo(ret.BaseInfo);

            UPdateRoleInfo();
        }
    }

    /// <summary>
    /// 穿戴装备返回处理
    /// </summary>
    /// <param name="data"></param>
    private void OnRolePutOnEquipHandle(ByteString data)
    {
        PutOnEquipRet ret = PutOnEquipRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnRolePutOnEquipHandle::" + ret.ToString());
            // 更新角色背包相关 UI
            _mainView.UpdateRoleKnapsackSlot(ret.KnapsackSlot);
            // 更新角色属性窗口中的装备格子
            _mainView.UpdataRoleWearEquipSlot(ret.WearEquipSlot);
            // 更新角色基础信息并刷新 UI
            ApplyMainRoleBaseInfo(ret.BaseInfo);

            UPdateRoleInfo();
        }
    }


    /// <summary>
    /// 背包格子移动相关返回处理
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleKnapsackSlotMoveHandle(ByteString data)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("更新角色背包数据::" + ret.ToString());
            // 更新角色背包相关 UI
            for (int i = 0; i < ret.RoleKnapsackSlotLst.Count; i++)
            {
                _mainView.UpdateRoleKnapsackSlot(ret.RoleKnapsackSlotLst[i]);
            }
        }
    }

    /// <summary>
    /// 角色购买物品返回处理
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleBuyItemHandle(ByteString data)
    {
        RoleBuyItemRet ret = RoleBuyItemRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnRoleBuyItemHandle::" + ret.ToString());
            // 更新角色背包相关 UI
            // UIRoot.Instance.MainViewCtrl.RefreshWindow(windowType.RoleAttributeWindow, ret.RoleWearEquipLst);
            _mainView.UpdateRoleKnapsackSlot(ret.KnapsackSlot);

            Global.Instance.MRinfo.Money = ret.Money;
            _mainView.UpdataknapsackMoney();// 更新背包金钱显示

            ItemInfo itemInfo = LubanMGR.Instance.GetItemInfoById(ret.KnapsackSlot.ItemId);
            if (itemInfo != null)
            {
                TipsMgr.Instance.ShowSystemTips($"购买物品成功:{itemInfo.Name} X{ret.KnapsackSlot.Count}");
            }
        }
    }

    /// <summary>
    /// 服务端返回角色穿戴装备信息
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleWearEquipInfoHandle(ByteString data)
    {
        RoleWearEquipInfoRet ret = RoleWearEquipInfoRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnRoleKnapsackInfoHandle::" + ret.ToString());
            // 更新穿戴装备相关 UI
            UIRoot.Instance.MainViewCtrl.RefreshWindow(windowType.RoleAttributeWindow, ret.RoleWearEquipLst);
        }
    }


    /// <summary>
    /// 服务端返回角色背包数据
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleKnapsackInfoHandle(ByteString data)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnRoleKnapsackInfoHandle::" + ret.ToString());
            // 更新背包相关 UI
            UIRoot.Instance.MainViewCtrl.RefreshWindow(windowType.KnapsackWindow, ret.RoleKnapsackSlotLst);
        }
    }

    /// <summary>
    /// 服务端返回角色技能数据
    /// </summary>
    /// <param name="data"></param>
    private void OnRoleSkillInfoHandle(ByteString data)
    {
        RoleSkillInfoRet ret = RoleSkillInfoRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnRoleSkillInfoHandle::" + ret.ToString());
            // 更新技能相关 UI
            UIRoot.Instance.MainViewCtrl.RefreshWindow(windowType.SkillInfoWinodow, ret.RoleSkillInfoLst);
            // 更新技能槽相关 UI
            UIRoot.Instance.MainViewCtrl.RefreshWindow(windowType.RoleCurrtInfowWinodw, ret.RoleSkillInfoLst);
        }
    }

    private static void ApplyMainRoleBaseInfo(RoleBaseInfo incoming)
    {
        if (Global.Instance?.MRinfo == null || incoming == null) return;
        Global.Instance.MRinfo.BaseInfo = incoming;
        if (Global.Instance.IsAwaitingRevive && Global.Instance.MRinfo.BaseInfo != null)
            Global.Instance.MRinfo.BaseInfo.CurrHp = 0;
    }

}
