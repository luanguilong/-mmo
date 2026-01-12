using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Game_RoleCtrl : IContainer
{
    //游戏逻辑服务器，作为客户端时候，接收到中心服务器发来的数据
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);

        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_RoleSkillInfoCode:
                OnRoleSkillInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackInfoCode:
                OnRoleKnapsackInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleWearEquipInfoCode:
                OnRoleWearEquipInfoResultHandle(session, basePackage);
                break;
        }
    }

    //返回角色穿戴的装备信息
    private void OnRoleWearEquipInfoResultHandle(Session session, BasePackage basePackage)
    {
        RoleWearEquipInfoRet ret = RoleWearEquipInfoRet.Parser.ParseFrom(basePackage.Data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(ret.RoleId);
            if (onlineRole != null)
            {
                //缓存角色穿戴的装备信息
                onlineRole.WearEquipInfo = ret;
            }
        }
        LogMsg.Info("OnRoleWearEquipInfoResultHandle:" + ret.ToString());

        //把结果数据返回网关端
        session.SendData(basePackage);
    }

    //返回角色背包数据
    private void OnRoleKnapsackInfoResultHandle(Session session, BasePackage basePackage)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(basePackage.Data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(ret.RoleId);
            if (onlineRole != null)
            {
                //缓存角色背包信息
                onlineRole.KnapsackInfo = ret;
            }
        }
        LogMsg.Info("OnRoleKnapsackInfoResultHandle:" + ret.ToString());
        //把结果数据返回网关端
        session.SendData(basePackage);
    }

    //角色技能信息返回数据
    private void OnRoleSkillInfoResultHandle(Session session, BasePackage basePackage)
    {
        RoleSkillInfoRet ret = RoleSkillInfoRet.Parser.ParseFrom(basePackage.Data);
        if (ret != null && ret.CmdCode == CmdCode.Succe)
        {
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(ret.RoleId);
            if (onlineRole != null)
            {
                //缓存角色技能信息数据
                onlineRole.skillInfo = ret;
            }
        }
        LogMsg.Info("OnRoleSkillInfoResultHandle:" + ret.ToString());

        //把结果数据返回网关端
        session.SendData(basePackage);
    }

    public void OnInit()
    {

    }
    //游戏逻辑服务器，作为服务端时候，接受到网关服务器发来的数据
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
    //角色购买物品请求
    private void OnRoleBuyItemHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleBuyItemReq req = RoleBuyItemReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleBuyItemHandle::" + req.ToString());
        //在角色进入主城后，不频繁与数据库交互，断开链接或者下机后在保存数据

        //购买商品逻辑处理
        Game_RoleCtrlFun.Instance.RoleBuyItem(serverBase, basePackage, req);
    }

    //角色请求进入游戏世界
    private void OnEnterWorldHandle(ServerBase serverBase, BasePackage basePackage)
    {
        EnterWorldReq req = EnterWorldReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给中心服务器

        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnEnterWorldHandle::" + req.ToString());

        //同步角色数据
        if (req == null) { return; }
        OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
        if (onlineRole == null) { return; }

        //把当前玩家的数据，同步给其他在线玩家
        Game_WorldBC.Instance.RoleEntterWorldBC(onlineRole.MRinfo);
        //把其他的玩家数据，同步给当前玩家
        Game_WorldBC.Instance.otherOnlineRoleBC(serverBase, basePackage, onlineRole.MRinfo);

    }
}
