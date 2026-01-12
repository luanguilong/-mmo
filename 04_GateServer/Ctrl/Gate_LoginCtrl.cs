using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Gate_LoginCtrl : IContainer
{


    //网关服务器，作为客户端时候，接收到游戏逻辑服务器发来的数据
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.UnitySessionId);
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_LoginGameServerCode:
                OnLoginGameServerResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_CreateRoleCode:
                OnCreateRoleResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_StartGameCode:
                OnstartGameResultHandle(session, basePackage);
                break;
        }

    }
    //请求开始游戏，处理结果返回
    private void OnstartGameResultHandle(Session session, BasePackage basePackage)
    {
        StartGameRet ret = StartGameRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnstartGameResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }

        session._roleId = ret.MainRoleInfo.BaseInfo.RoleId;
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //创建角色请求返回数据
    private void OnCreateRoleResultHandle(Session session, BasePackage basePackage)
    {
        CreateRoleRet ret = CreateRoleRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnCreateRoleResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }
    //登录游戏服务器返回数据
    private void OnLoginGameServerResultHandle(Session session, BasePackage basePackage)
    {
        LoginGameServerRet ret = LoginGameServerRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnLoginGameServerResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }
    public void OnInit()
    {

    }


    //网关服务器，未作为服务端时候，接受到unity用户发来的数据
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_LoginGameServerCode:
                OnLoginGameServerHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_CreateRoleCode:
                OnCreateRoleHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_StartGameCode:
                OnStartGameHandle(serverBase, basePackage);
                break;
        }

    }
    //开始游戏请求
    private void OnStartGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        StartGameReq req = StartGameReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnStartGameHandle::" + req.ToString());
    }


    //请求创建角色
    private void OnCreateRoleHandle(ServerBase serverBase, BasePackage basePackage)
    {
        CreateRoleReq req = CreateRoleReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnCreateRoleHandle::" + req.ToString());
    }



    //请求登录服务器
    private void OnLoginGameServerHandle(ServerBase serverBase, BasePackage basePackage)
    {
        LoginGameServerReq req = LoginGameServerReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证请求数据的合法性
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnLoginGameServerHandle::" + req.ToString());
    }
}

