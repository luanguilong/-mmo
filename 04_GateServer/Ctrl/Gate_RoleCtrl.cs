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

            case NetDefine.CMD_RoleKnapsackInfoCode:
                OnRoleKnapsackInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleWearEquipInfoCode:
                OnRoleWearEquipInfoResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_EnterWorldCode:
                OnEnterWorldResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleBuyItemCode:
                OnRoleBuyItemResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackSlotMoveCode:
                OnRoleKnapsackSlotMoveResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackItemSplitCode:
                OnRoleKnapsackItemSplitResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackClearUpCode:
                OnRoleKnapsackClearUpResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RolePutOnEquipCode:
                OnRolePutOnEquipResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_RoleUnloadEquipCode:
                OnUnloadEquipResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_UpgradeSkillRetCode:
                LogMsg.Info($"开始处理技能升级响应");
                OnUpgradeSkillRetHandle(session, basePackage);
                break;
        }
    }


    // 处理技能升级响应
    private void OnUpgradeSkillRetHandle(Session session, BasePackage basePackage)
    {
        try
        {
            LogMsg.Info($"Gate_RoleCtrl.OnUpgradeSkillRetHandle: 处理技能升级响应");

            if (session == null)
            {
                LogMsg.Info($"找不到Unity客户端Session: UnitySessionId={basePackage.UnitySessionId}");
                return;
            }

            // 解析响应
            UpgradeSkillRet ret = UpgradeSkillRet.Parser.ParseFrom(basePackage.Data);
            LogMsg.Info($"响应内容: 角色{ret.RoleId} 技能{ret.SkillId} 新等级{ret.NewLevel}");

            // 发送给Unity客户端
            session.SendData(basePackage);
            LogMsg.Info($"已转发响应给Unity客户端, UnitySessionId={basePackage.UnitySessionId}");
        }
        catch (Exception ex)
        {
            LogMsg.Info($"OnUpgradeSkillRetHandle 解析错误: {ex.Message}");
        }
    }
    //卸载装备返回数据
    private void OnUnloadEquipResultHandle(Session session, BasePackage basePackage)
    {
        UnloadEquipRet ret = UnloadEquipRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnUnloadEquipResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //角色穿戴装备返回数据
    private void OnRolePutOnEquipResultHandle(Session session, BasePackage basePackage)
    {
        PutOnEquipRet ret = PutOnEquipRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRolePutOnEquipResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //角色进入游戏世界返回数据（游戏服 -> 网关 -> Unity）
    private void OnEnterWorldResultHandle(Session session, BasePackage basePackage)
    {
        if (session == null)
        {
            LogMsg.Info($"[Gate] EnterWorld 找不到 Unity Session, UnitySessionId={basePackage.UnitySessionId}");
            return;
        }

        MainRoleInfo mrInfo = MainRoleInfo.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("[Gate] OnEnterWorldResultHandle::" + mrInfo);

        session.SendData(basePackage);
    }

    //角色背包整理返回数据
    private void OnRoleKnapsackClearUpResultHandle(Session session, BasePackage basePackage)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleKnapsackClearUpResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //角色背包中拆分物品返回数据
    private void OnRoleKnapsackItemSplitResultHandle(Session session, BasePackage basePackage)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleKnapsackItemSplitResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //角色背包格子移动返回数据
    private void OnRoleKnapsackSlotMoveResultHandle(Session session, BasePackage basePackage)
    {
        RoleKnapsackInfoRet ret = RoleKnapsackInfoRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnRoleKnapsackSlotMoveResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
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
            case NetDefine.CMD_RoleKnapsackSlotMoveCode:
                OnRoleKnapsackSlotMoveHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackItemSplitCode:
                OnRoleKnapsackItemSplitHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleKnapsackClearUpCode:
                OnRoleKnapsackClearUpHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RolePutOnEquipCode:
                OnRolePutOnEquipHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleUnloadEquipCode:
                OnRoleUnloadEquipHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleMoveCode:
                OnRoleMoveHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_RoleChangStateCOde:
                OnRoleChangStateHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_UpgradeSkillReqCode:
                OnUpgradeSkillReqHandle(serverBase, basePackage);
                break;


        }
    }

    // 处理技能升级请求
    private void OnUpgradeSkillReqHandle(ServerBase serverBase, BasePackage basePackage)
    {
        try
        {
            LogMsg.Info($"OnUpgradeSkillReqHandle: 收到技能升级请求, 协议码={basePackage.ProtoCode}");

            UpgradeSkillReq req = UpgradeSkillReq.Parser.ParseFrom(basePackage.Data);
            LogMsg.Info($"OnUpgradeSkillReqHandle: 角色{req.RoleId} 请求升级技能{req.SkillId}");

            // 获取Unity客户端Session
            Session session = serverBase as Session;
            if (session == null)
            {
                LogMsg.Info("错误: 无法获取Unity客户端Session");
                return;
            }

            LogMsg.Info($"客户端SessionId: {session.SessionId}");

            // 设置unity_session_id
            basePackage.UnitySessionId = session.SessionId;

            LogMsg.Info($"转发请求: UnitySessionId={basePackage.UnitySessionId}");

            // 转发给游戏服务器
            if (session._client != null)
            {
                session._client.SendData(basePackage);
            }
            else
            {
                LogMsg.Info($"错误: 游戏服务器客户端连接为空");
            }
        }
        catch (Exception ex)
        {
            LogMsg.Info($"OnUpgradeSkillReqHandle 解析错误: {ex.Message}");
        }
    }


    //角色改变状态请求
    private void OnRoleChangStateHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleChangStateReq req = RoleChangStateReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleChangStateHandle::" + req.ToString());
    }

    //角色移动请求
    private void OnRoleMoveHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleMoveReq req = RoleMoveReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleMoveHandle::" + req.ToString());
    }

    private void OnRoleUnloadEquipHandle(ServerBase serverBase, BasePackage basePackage)
    {
        UnloadEquipReq req = UnloadEquipReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleUnloadEquipHandle::" + req.ToString());
    }

    //穿戴装备请求
    private void OnRolePutOnEquipHandle(ServerBase serverBase, BasePackage basePackage)
    {
        PutOnEquipReq req = PutOnEquipReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRolePutOnEquipHandle::" + req.ToString());
    }

    //角色背包整理的请求
    private void OnRoleKnapsackClearUpHandle(ServerBase serverBase, BasePackage basePackage)
    {
        KnapsackClearUpReq req = KnapsackClearUpReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleKnapsackClearUpHandle::" + req.ToString());
    }

    //角色背包中拆分物品的请求
    private void OnRoleKnapsackItemSplitHandle(ServerBase serverBase, BasePackage basePackage)
    {
        knapsackItemSplitReq req = knapsackItemSplitReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleKnapsackItemSplitHandle::" + req.ToString());
    }

    //角色背包格子移动的请求
    private void OnRoleKnapsackSlotMoveHandle(ServerBase serverBase, BasePackage basePackage)
    {
        knapsackSlotMoveReq req = knapsackSlotMoveReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给游戏逻辑服务器
        //todo 验证数据合法性
        //
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnRoleKnapsackSlotMoveHandle::" + req.ToString());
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

