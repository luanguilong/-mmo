using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Game_LoginCtrl : IContainer
{

    //游戏逻辑服务器，作为客户端时候，接受到中心服务器发来的数据
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);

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
    //请求开始游戏处理结果返回
    private void OnstartGameResultHandle(Session session, BasePackage basePackage)
    {
        StartGameRet ret = StartGameRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnstartGameResultHandle:" + ret.ToString());

        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            OnlineRole onlineRole = new OnlineRole()
            {
                unitySessionId = basePackage.UnitySessionId,
                GetSessionId = basePackage.GateSessionId,
                MRinfo = ret.MainRoleInfo,
            };
            //存储当前玩家数据到服务端
            Game_Global.Instance.AddOnLineRole(ret.MainRoleInfo.BaseInfo.RoleId, onlineRole);
        }

        //把结果数据返回网关端
        session.SendData(basePackage);
    }

    //创建角色请求返回数据
    private void OnCreateRoleResultHandle(Session session, BasePackage basePackage)
    {
        CreateRoleRet ret = CreateRoleRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnCreateRoleResultHandle:" + ret.ToString());
        //把结果数据返回网关端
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
        //把结果数据发送到网关
        session.SendData(basePackage);
    }

    public void OnInit()
    {

    }

    //游戏逻辑服务器，作为服务端时，接受到网关服务器发来的数据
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
            case NetDefine.CMD_RoleExitGameCode:
                OnRoleExitGameHandle(serverBase, basePackage);
                break;
        }
    }
    //角色退出游戏请求
    private void OnRoleExitGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleExitGameReq req = RoleExitGameReq.Parser.ParseFrom(basePackage.Data);

        LogMsg.Info("OnRoleExitGameHandle::" + req.ToString());

        OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
        if (onlineRole != null)
        {
            //1.发送当前角色信息给中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleInfoCode, onlineRole.MRinfo.ToByteString());
            //2.发送技能数据给中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleSkillInfoCode, onlineRole.skillInfo.ToByteString());
            //3.发送背包数据给中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleKnapsackInfoCode, onlineRole.KnapsackInfo.ToByteString());
            //4.发送穿戴装备数据给中心服务器
            serverBase._client.SendData(basePackage, NetDefine.CMD_UpdateRoleWearEquipInfoCode, onlineRole.WearEquipInfo.ToByteString());
            //5.移除当前在线玩家数据
            Game_Global.Instance.RemoveOnLineRole(req.RoleId);
        }
    }

    //开始游戏请求
    private void OnStartGameHandle(ServerBase serverBase, BasePackage basePackage)
    {
        StartGameReq req = StartGameReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给中心服务器

        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnStartGameHandle::" + req.ToString());
    }

    //请求创建角色
    private void OnCreateRoleHandle(ServerBase serverBase, BasePackage basePackage)
    {
        CreateRoleReq req = CreateRoleReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给中心服务器

        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnCreateRoleHandle::" + req.ToString());
    }

    //请求登录服务器
    private void OnLoginGameServerHandle(ServerBase serverBase, BasePackage basePackage)
    {
        LoginGameServerReq req = LoginGameServerReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给中心服务器

        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnLoginGameServerHandle::" + req.ToString());
    }
}

