using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
//创建角色窗口
//当前就一个角色，所以默认角色为这个遗忘者
public class CreateRoleWindow : WindowBase
{
    [SerializeField, Header("昵称输入框")] private TMP_InputField _IptNickname;

    public Action<string> CreateRoleBtnClickAction;
    public void OnCreateRoleBtnClicked()
    {
        //判断输入框是否为空
        if (string.IsNullOrEmpty(_IptNickname.text))
        {
            TipsMgr.Instance.ShowSystemTips("请输入昵称");
            return;
        }
        //昵称合法性
        CreateRoleBtnClickAction?.Invoke(_IptNickname.text);

        //服务器验证，是否创建成功
        //CreateRoleReq req = new CreateRoleReq()
        //{
        //    AccountId = Global.Instance.LoginInfo.AccountId,
        //    GameServerId = Global.Instance.LoginInfo.GameServers.ServerId,
        //    Nickname = _IptNickname.text,
        //    JobId = 1,//默认为1，目前只有一个职业
        //};
        //NetSocketMgr.Client.SendData(NetDefine.CMD_CreateRoleCode, req.ToByteString());
        //跳转选择角色界面
        //UIRoot.Instance.CreateRoleViewCtrl.ShowWindow(windowType.SelectRoleWindow);
    }
}
