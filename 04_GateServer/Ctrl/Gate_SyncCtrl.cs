using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Gate_SyncCtrl : IContainer
{
    //网关服务器，作为客户端时候，接收到游戏逻辑服务器发来的数据
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.UnitySessionId);
        if (session == null)
        {
            LogMsg.Info($"[Gate_SyncCtrl] GetSession failed, UnitySessionId={basePackage.UnitySessionId}, protoCode={basePackage.ProtoCode}");
            return;
        }
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_SyncRoleEnterWorld:
            case NetDefine.CMD_SyncOtherOnlineRole:
                OnSyncOtherOnlineRoleResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncOtherRoleMove:
                OnSyncOtherRoleMoveResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncOtherRoleChangState:
                OnSyncOtherRoleChangStateResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncOtherRoleExitGame:
                OnSyncOtherRoleExitGameResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_MonsterGenerateCode:
                OnMonsterGenrateResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_MonsterRemoveCode:
                OnMonsterRemoveResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_MonsterRandMoveCode:
                OnMonsterRandMoveResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_MonsterIdleStateCode:
                OnSyncMonsterIdleStateResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncMonsterRandWalkCode:
                OnMonsterRandwalkResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_SyncMonsterAttackCode:
                OnSyncMonsterAttackResultHandle(session, basePackage);
                break;
        }
    }
    //同步怪兽发起攻击
    private void OnSyncMonsterAttackResultHandle(Session session, BasePackage basePackage)
    {
        RoleAttackRet ret = RoleAttackRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info(" OnSyncMonsterAttackResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步怪兽行走
    private void OnMonsterRandwalkResultHandle(Session session, BasePackage basePackage)
    {
        MonsterRandWalkRet ret = MonsterRandWalkRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info(" OnMonsterRandwalkResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步切换为idle
    private void OnSyncMonsterIdleStateResultHandle(Session session, BasePackage basePackage)
    {
        MonsterIdleStateRet ret = MonsterIdleStateRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnSyncMonsterIdleStateResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步怪兽随机移动
    private void OnMonsterRandMoveResultHandle(Session session, BasePackage basePackage)
    {
        MonsterRandMoveRet ret = MonsterRandMoveRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnMonsterRandMoveResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步怪兽移除
    private void OnMonsterRemoveResultHandle(Session session, BasePackage basePackage)
    {
        MonsterRemoveRet ret = MonsterRemoveRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnMonsterRemoveResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步怪兽生成
    private void OnMonsterGenrateResultHandle(Session session, BasePackage basePackage)
    {
        RoleBaseInfo ret = RoleBaseInfo.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnMonsterGenrateResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步其他玩家退出游戏
    private void OnSyncOtherRoleExitGameResultHandle(Session session, BasePackage basePackage)
    {
        OtherRoleExitGameRet ret = OtherRoleExitGameRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnSyncOtherRoleExitGameResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步其他玩家状态信息
    private void OnSyncOtherRoleChangStateResultHandle(Session session, BasePackage basePackage)
    {
        OtherChangStateRet ret = OtherChangStateRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnSyncOtherRoleChangStateResultHandle::" + ret.ToString());

        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //同步其他在线玩家移动
    private void OnSyncOtherRoleMoveResultHandle(Session session, BasePackage basePackage)
    {
        OtherRoleMoveRet ret = OtherRoleMoveRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnSyncOtherRoleMoveResultHandle::" + ret.ToString());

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

    public void OnInit()
    {

    }


    //网关服务器，作为服务端时候，接受到unity用户发来的数据
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {

    }


}

