using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateRoleCtrl : CtrlBase
{
    private CreateRoleView _createRoleView;
    public CreateRoleCtrl(UIbase View) : base(View)
    {
        _createRoleView = View as CreateRoleView;
        _createRoleView.InitView();

        RegistCommand();
    }

    public void RegistCommand()
    {
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_CreateRoleCode, OnCreateRoleHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_StartGameCode, OnStartGameHandle);
        _createRoleView.RegistCreateRoleBtnClick(OnCreateRoleBtnClicked);
        _createRoleView.RegistStartGameBtnClicked(OnStartGameBtnClicked);
    }
    /// <summary>
    /// 开始游戏请求返回处理结果
    /// </summary>
    /// <param name="data"></param>
    private void OnStartGameHandle(ByteString data)
    {
        StartGameRet ret = StartGameRet.Parser.ParseFrom(data);
        if (ret != null)
        {
            Debug.Log("OnStartGameHandle:" + ret.ToString());

            //1.缓存主角信息
            Global.Instance.MRinfo = ret.MainRoleInfo;
            //2.加载主城场景
            SceneMGR.Instance.LoadScene(SceneType.Scene_MainCity, () =>
            {
                //3.隐藏Create Role相关View
                UIRoot.Instance.CreateRoleViewCtrl.ShowView(false);
                UIRoot.Instance.LoginViewCtrl?.ShowView(false);
                //4.初始化主城相关的UI控制
                UIRoot.Instance.InitMainCtrl();
            });



        }
    }

    /// <summary>
    /// 开始游戏按钮点击事件
    /// </summary>
    /// <param name="obj"></param>
    private void OnStartGameBtnClicked(int roleId)
    {
        StartGameReq req = new StartGameReq()
        {
            RoleId = roleId
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_StartGameCode, req.ToByteString());
    }

    private void OnCreateRoleBtnClicked(string nickname)
    {
        CreateRoleReq req = new CreateRoleReq()
        {
            AccountId = Global.Instance.LoginInfo.AccountId,
            GameServerId = Global.Instance.LoginInfo.GameServers.ServerId,
            Nickname = nickname,
            JobId = 1,//默认是1， 目前只有一个
        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_CreateRoleCode, req.ToByteString());
    }

    /// <summary>
    /// 创建角色 返回数据
    /// </summary>
    /// <param name="data"></param>
    /// <exception cref="NotImplementedException"></exception>
    private void OnCreateRoleHandle(ByteString data)
    {
        CreateRoleRet ret = CreateRoleRet.Parser.ParseFrom(data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            Debug.Log("创建角色成功:" + ret.ToString());
            TipsMgr.Instance.ShowSystemTips("创建角色成功:");
            ShowWindow(windowType.SelectRoleWindow, ret);
        }
    }
}
