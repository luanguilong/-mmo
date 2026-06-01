using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//创建角色和选择角色
public class CreateRoleView : UIbase
{
    [SerializeField, Header("创建角色window")] private CreateRoleWindow _CreateRoleWindow;
    [SerializeField, Header("选择角色window")] private SelectRoleWindow _SelectRoleWindow;
    public override void InitView()
    {
        base.InitView();
        windowDic.Add(windowType.CreateRoleWindow, _CreateRoleWindow);
        windowDic.Add(windowType.SelectRoleWindow, _SelectRoleWindow);
    }
    public void RegistCreateRoleBtnClick(Action<string> action)
    {
        _CreateRoleWindow.CreateRoleBtnClickAction = action;
    }

    public void RegistStartGameBtnClicked(Action<int> action)
    {
        _SelectRoleWindow.StartGameBtnClicked = action;
    }
}
