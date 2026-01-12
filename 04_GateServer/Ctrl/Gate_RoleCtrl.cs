using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Gate_RoleCtrl : IContainer
{
    //网关服务器，作为客户端时候，接收到游戏逻辑服务器发来的数据
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.UnitySessionId);

        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_RoleSkillInfoCode:
                OnRoleSkillInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncRoleEnterWorld:
            case NetDefine.CMD_SyncOtherOnlineRole:
                OnSyncOtherOnlineRoleResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackInfoCode:
                OnRoleKnapsackInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleWearEquipInfoCode:
                OnRoleWearEquipInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleBuyItemCode:
                OnRoleBuyItemResultHandle(session, basePackage);
                break;
        }
    }
    /// <summary>
    /// 角色购买物品返回数据
    /// </summary>
    /// <param name="session"></param>
    /// <param name="basePackage"></param>
    private void OnRoleBuyItemResultHandle(Session session, BasePackage basePackage)
    {
        RoleBuyItemRet ret = RoleBuyItemRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleBuyItemResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //返回角色穿戴的装备信息
    private void OnRoleWearEquipInfoResultHandle(Session session, BasePackage basePackage)
    {
        RoleWearEquipInfoRet ret = RoleWearEquipInfoRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleWearEquipInfoResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //返回角色背包数据
    private void OnRoleKnapsackInfoResultHandle(Session session, BasePackage basePackage)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleKnapsackInfoResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步其他在线玩家
    private void OnSyncOtherOnlineRoleResultHandle(Session session, BasePackage basePackage)
    {
        RoleBaseInfo ret = RoleBaseInfo.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnSyncOtherOnlineRoleResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    private void OnRoleSkillInfoResultHandle(Session session, BasePackage basePackage)
    {
        RoleSkillInfoRet ret = RoleSkillInfoRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleSkillInfoResultHandle::" + ret.ToString());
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

    //网关服务器，作为服务端时候，接受到unity用户发来的数据
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_EnterWorldCode:
                OnEnterWorldHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleBuyItemCode:
                OnRoleBuyItemHandle(serverBase, basePackage);
                break;

        }
    }
    //角色购买商品的请求
    private void OnRoleBuyItemHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleBuyItemReq req = RoleBuyItemReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleBuyItemHandle::" + req.ToString());
    }

    //角色进入游戏世界的请求
    private void OnEnterWorldHandle(ServerBase serverBase, BasePackage basePackage)
    {

        EnterWorldReq req = EnterWorldReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnEnterWorldHandle::" + req.ToString());
    }
}

