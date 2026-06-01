using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
//登录模块控制器
//对视图进行显示隐藏，以及数据传输
public class LoginCtrl : CtrlBase
{
    private Loginview _loginview;

    private int _serverId;

    public LoginCtrl(UIbase View) : base(View)
    {
        _loginview = View as Loginview;
        _loginview.InitView();

        RegistCpmmand();
    }

    private void RegistCpmmand()
    {
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_RegistCode, OnRegistHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_LoginCode, OnLoginHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_GetServerListCode, OnGetServerListHandle);
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_LoginGameServerCode, OnLoginGameServerHandle);

        //注册点击事件
        _loginview.RegistGameServerBtnClicked(OnGameServerBtnClicked);
    }
    //开始登录游戏服
    private void OnGameServerBtnClicked(GameServer server)
    {
        _serverId = server.ServerId;
        //开始连接网关服务器
        NetSocketMgr.Instance.ConnectServer(server.IpHost, server.Prot, OnConnSucced, OnConnFailed);

    }

    //连接服务端失败
    private void OnConnFailed()
    {
        TipsMgr.Instance.ShowSystemTips("连接服务端失败");
    }
    //连接服务端成功
    private void OnConnSucced()
    {
        Debug.Log("连接服务端成功");
        LoginGameServerReq req = new LoginGameServerReq()
        {
            AccountId = Global.Instance.LoginInfo.AccountId,
            GameServerId = _serverId,

        };
        NetSocketMgr.Client.SendData(NetDefine.CMD_LoginGameServerCode, req.ToByteString());
    }

    //登录游戏服务器返回数据
    private void OnLoginGameServerHandle(ByteString data)
    {
        LoginGameServerRet ret = LoginGameServerRet.Parser.ParseFrom(data);
        // 1. 增强空值判断
        if (ret == null)
        {
            Debug.LogError("LoginGameServerRet 解析为空！");
            return;
        }

        // 2. 修正判断条件：不仅要成功，还要有返回数据（这是原流程）
        if (ret.CmdCode == CmdCode.Succe) // 跳转创建角色场景
        {
            Debug.Log("登录游戏服务器返回数据::" + ret.ToString());

            SceneMGR.Instance.LoadScene(SceneType.Scene_CreateRole, () =>
            {
                UIRoot.Instance.LoginViewCtrl.ShowView(false);

                // 3. 修复核心：严格判断 CreateRoleInfo 及其有效字段
                if (ret.CreateRoleInfo != null && ret.CreateRoleInfo.RoleId > 0)
                {
                    // 情况A：有角色信息 -> 跳转选角色UI (保持原逻辑)
                    UIRoot.Instance.CreateRoleViewCtrl.ShowWindow(windowType.SelectRoleWindow, ret.CreateRoleInfo);
                }
                else
                {
                    // 情况B：无有效角色信息 -> 跳转创建角色UI (保持原逻辑)
                    UIRoot.Instance.CreateRoleViewCtrl.ShowWindow(windowType.CreateRoleWindow);
                }
            });
        }
        else
        {
            // 4. 新增：处理非成功状态码，避免静默失败
            Debug.LogWarning($"登录游戏服务器未返回成功码。接收到的状态码: {ret.CmdCode}");
            // 此处可添加用户提示，例如：UIRoot.Instance.ShowMessage("登录服务器失败");
        }
    }

    //获取服务器列表返回数据
    private void OnGetServerListHandle(ByteString data)
    {
        GetServerListRet ret = GetServerListRet.Parser.ParseFrom(data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            Debug.Log("获取服务器数据::" + ret.ToString());

            ShowWindow(windowType.ServerListWindow, ret);
        }
    }

    //登录请求结果返回数据
    private void OnLoginHandle(ByteString data)
    {
        LoginRet ret = LoginRet.Parser.ParseFrom(data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            Debug.Log("登录成功" + ret.ToString());
            TipsMgr.Instance.ShowSystemTips("登录成功");
            Global.Instance.LoginInfo = ret;
            ShowWindow(windowType.GameServerWindow, ret.GameServers);
        }
        else
        {
            Debug.Log("登录失败" + ret.ToString());
            TipsMgr.Instance.ShowSystemTips("登录失败");

        }
    }

    //处理服务端返回回来的注册的结果
    private void OnRegistHandle(ByteString data)
    {
        RegistRet ret = RegistRet.Parser.ParseFrom(data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            Debug.Log("注册成功");
            TipsMgr.Instance.ShowSystemTips("注册成功");
            ShowWindow(windowType.LoginWindow);
        }
        else
        {
            Debug.Log("注册失败" + ret.ToString());
            TipsMgr.Instance.ShowSystemTips("注册失败");
        }

    }
}
