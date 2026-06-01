using cfg;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NpcCtrl : RoleCtrlBase
{
    private NpcInfo _npcInfo;
    internal override void InitCtrl(RoleType roleType, RoleBaseInfo baseInfo)
    {
        base.InitCtrl(roleType, baseInfo);
        _npcInfo = LubanMGR.Instance.GetNpcInfoById(baseInfo.RoleId);
    }
    internal void OpenTalk(RoleCtrlBase mainRole)
    {
        //距离npc过远，提示
        if (Vector3.Distance(transform.position, mainRole.transform.position) > 10)
        {
            TipsMgr.Instance.ShowSystemTips("距离过远");
            return;
        }

        //朝向角色
        // transform.LookAtTarget(mainRole.transform);

        //显示talkwindow
        UIRoot.Instance.MainViewCtrl.ShowMainWindow(windowType.TalkWindow, _npcInfo);
    }
}
