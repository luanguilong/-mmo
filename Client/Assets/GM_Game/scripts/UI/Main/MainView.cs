using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**
 * Title:主城场景相关的View
 * Description: 角色信息面板，聊天窗口，小地图，背包信息窗口，技能信息窗口，NPC等等相关的UI
 */


public class MainView : UIbase
{
    [SerializeField, Header("角色当前信息Window")] private RoleCurthfoWindow _roleCurrtInfoWindow;
    [SerializeField, Header("技能信息Window")] private SkillInfoWindow _SkillInfoWindow;
    [SerializeField, Header("背包Window")] private KnapsackWindow _knapsackWindow;
    [SerializeField, Header("交谈相关的Window")] private TalkWindow _talkWindow;
    [SerializeField, Header("商品Window")] private ShopWindow _shopWindow;
    [SerializeField, Header("角色属性Window")] private RoleAttriButeWindow _roleAttributeWindow;
    [SerializeField, Header("死亡Window")] private DeadWindow _deadWindow;

    public override void InitView()
    {
        base.InitView();

        windowDic[windowType.RoleCurrtInfowWinodw] = _roleCurrtInfoWindow;
        windowDic[windowType.SkillInfoWinodow] = _SkillInfoWindow;
        windowDic[windowType.KnapsackWindow] = _knapsackWindow;
        windowDic[windowType.TalkWindow] = _talkWindow;
        windowDic[windowType.ShopWindow] = _shopWindow;
        windowDic[windowType.RoleAttributeWindow] = _roleAttributeWindow;
        if (_deadWindow != null)
        {
            windowDic[windowType.DeadWindow] = _deadWindow;

            _deadWindow.show(false);
        }
        else
        {
            Debug.LogWarning("MainView.InitView: DeadWindow is null. Please bind _deadWindow in Inspector.");
        }


        _roleCurrtInfoWindow.InitWindow();
        _roleAttributeWindow.InitWindow();
        _knapsackWindow.InitWindow();
    }
    public void UpdateRoleKnapsackSlot(RoleKnapsackSlot knapsackSlot)
    {
        _knapsackWindow.UpdateKnapsackSlot(knapsackSlot);
    }

    internal void UpdataknapsackMoney()
    {
        _knapsackWindow.InitWindow();
    }

    internal void UPdataRoleAttr()
    {
        _roleAttributeWindow.InitWindow();
    }

    internal void UPdataRoleInfo()
    {
        _roleCurrtInfoWindow.UpdateRoleInfo();
    }

    internal void UpdataRoleWearEquipSlot(RoleWearEquipSlot wearEquipSlot)
    {
        _roleAttributeWindow.UpdataRoleWearEquipSlot(wearEquipSlot);
    }
}
