using Google.Protobuf;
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
            case NetDefine.CMD_EnterWorldCode:
                OnEnterWorldResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_UpgradeSkillRetCode:
                LogMsg.Info($"开始处理技能升级响应");
                OnUpgradeSkillRetHandle(serverBase, basePackage);
                break;

        }
    }

    //角色进入游戏世界返回数据
    private void OnEnterWorldResultHandle(Session session, BasePackage basePackage)
    {
        MainRoleInfo mrInfo = MainRoleInfo.Parser.ParseFrom(basePackage.Data);
        if (mrInfo == null || mrInfo.BaseInfo == null)
        {
            LogMsg.Info("[OnEnterWorldResultHandle] MainRoleInfo 为空，跳过加入在线列表");
            return;
        }

        int roleId = mrInfo.BaseInfo.RoleId;
        ResolveEnterWorldSession(roleId, basePackage, out int unitySessionId, out int gateSessionId);

        OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(roleId);
        if (onlineRole != null)
        {
            onlineRole.unitySessionId = unitySessionId;
            onlineRole.GateSessionId = gateSessionId;
            onlineRole.MRinfo = mrInfo;
            LogMsg.Info($"[OnEnterWorldResultHandle] 玩家 {roleId} 更新在线数据（保留技能/背包缓存）");
        }
        else
        {
            onlineRole = new OnlineRole()
            {
                unitySessionId = unitySessionId,
                GateSessionId = gateSessionId,
                MRinfo = mrInfo,
            };
            Game_Global.Instance.AddOnLineRole(roleId, onlineRole);
            LogMsg.Info($"[OnEnterWorldResultHandle] 玩家 {roleId} 首次加入在线列表");
        }

        // 先通知其他在线玩家，再转发给当前玩家
        Game_WorldBC.Instance.RoleEntterWorldBC(mrInfo);

        if (session == null)
        {
            session = SessionMgr.Instance.GetSession(gateSessionId);
        }
        if (session == null)
        {
            LogMsg.Info($"[OnEnterWorldResultHandle] 找不到 Gate Session, GateSessionId={gateSessionId}, RoleId={roleId}");
            return;
        }

        // 转发进世界结果给 Unity（与技能/背包回包一致）
        session.SendData(basePackage);

        Game_WorldBC.Instance.otherOnlineRoleBC(session, basePackage, mrInfo);
    }

    private static void ResolveEnterWorldSession(int roleId, BasePackage basePackage, out int unitySessionId, out int gateSessionId)
    {
        PendingEnterWorldSession? pending = Game_Global.Instance.TakePendingEnterWorld(roleId);
        unitySessionId = pending?.UnitySessionId ?? basePackage.UnitySessionId;
        gateSessionId = pending?.GateSessionId ?? basePackage.GateSessionId;

        if (unitySessionId == 0)
        {
            unitySessionId = basePackage.UnitySessionId;
        }
        if (gateSessionId == 0)
        {
            gateSessionId = basePackage.GateSessionId;
        }

        basePackage.UnitySessionId = unitySessionId;
        basePackage.GateSessionId = gateSessionId;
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
            // 在相应的switch-case中添加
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
            UpgradeSkillReq req = UpgradeSkillReq.Parser.ParseFrom(basePackage.Data);
            LogMsg.Info($"OnUpgradeSkillReqHandle: 角色{req.RoleId} 请求升级技能{req.SkillId}");

            // 1. 先检查本地条件
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole == null)
            {
                LogMsg.Info($"角色{req.RoleId} 不在线");
                SendErrorResponse(serverBase, basePackage, CmdCode.RoleNoExist);
                return;
            }

            MainRoleInfo roleData = onlineRole.MRinfo;
            if (roleData == null)
            {
                LogMsg.Info($"角色{req.RoleId} 数据为空");
                SendErrorResponse(serverBase, basePackage, CmdCode.RoleNoExist);
                return;
            }

            // 检查技能点
            if (roleData.SkillUpPoint < 1)
            {
                LogMsg.Info($"角色{req.RoleId} 技能点不足: {roleData.SkillUpPoint}");
                SendErrorResponse(serverBase, basePackage, CmdCode.SkillPointNotEnough);
                return;
            }

            // 2. 转发请求到中心服务器
            LogMsg.Info($"转发技能升级请求到中心服务器");

            // 通过当前连接的 _client 转发到中心服务器
            if (serverBase._client != null)
            {
                serverBase._client.SendData(basePackage);
            }
            else
            {
                LogMsg.Info($"错误: 中心服务器客户端连接为空");
                SendErrorResponse(serverBase, basePackage, CmdCode.ServerError);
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
        LogMsg.Info("OnRoleChangStateHandle::" + req.ToString());

        //获取到当前角色的信息数据
        if (req != null)
        {
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null && onlineRole.MRinfo != null)
            {
                //更新角色状态数据 todo
                // onlineRole.MRinfo.BaseInfo.Pos = $"{req.PosX}_{req.PosY}_{req.PosZ}_{req.RotateY}";

                //广播角色状态数据给其他在线玩家
                Game_WorldBC.Instance.RoleChangStateWorldBC(onlineRole.MRinfo, req);
            }
        }
    }

    private void OnRoleMoveHandle(ServerBase serverBase, BasePackage basePackage)
    {
        RoleMoveReq req = RoleMoveReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleMoveHandle::" + req.ToString());

        //获取到当前角色的信息数据
        if (req != null)
        {
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null && onlineRole.MRinfo != null)
            {
                //更新角色位置数据
                onlineRole.MRinfo.BaseInfo.Pos = $"{req.PosX}_{req.PosY}_{req.PosZ}_{req.RotateY}";

                //广播角色移动数据给其他在线玩家
                Game_WorldBC.Instance.RoleMoveWorldBC(onlineRole.MRinfo, req);
            }
        }
    }

    //卸载装备请求
    private void OnRoleUnloadEquipHandle(ServerBase serverBase, BasePackage basePackage)
    {
        UnloadEquipReq req = UnloadEquipReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleUnloadEquipHandle::" + req.ToString());

        //卸载装备逻辑
        Game_RoleCtrlFun.Instance.RoleUnloadEquip(serverBase, basePackage, req);
    }

    //穿戴装备请求
    private void OnRolePutOnEquipHandle(ServerBase serverBase, BasePackage basePackage)
    {
        PutOnEquipReq req = PutOnEquipReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRolePutOnEquipHandle::" + req.ToString());

        //穿戴装备逻辑
        Game_RoleCtrlFun.Instance.RolePutOnEquip(serverBase, basePackage, req);
    }

    private void OnRoleKnapsackClearUpHandle(ServerBase serverBase, BasePackage basePackage)
    {
        KnapsackClearUpReq req = KnapsackClearUpReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleKnapsackClearUpHandle::" + req.ToString());

        //整理背包逻辑处理
        Game_RoleCtrlFun.Instance.RoleknapsackClearUp(serverBase, basePackage, req);
    }

    //角色背包物品拆分请求
    private void OnRoleKnapsackItemSplitHandle(ServerBase serverBase, BasePackage basePackage)
    {
        knapsackItemSplitReq req = knapsackItemSplitReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleKnapsackItemSplitHandle::" + req.ToString());

        //物品拆分逻辑处理
        Game_RoleCtrlFun.Instance.RoleKnapsackItemSplit(serverBase, basePackage, req);
    }

    //角色背包物品移动请求
    private void OnRoleKnapsackSlotMoveHandle(ServerBase serverBase, BasePackage basePackage)
    {
        knapsackSlotMoveReq req = knapsackSlotMoveReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRoleKnapsackSlotMoveHandle::" + req.ToString());

        //物品移动逻辑处理
        Game_RoleCtrlFun.Instance.RoleKnapsackSlotMove(serverBase, basePackage, req);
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
        LogMsg.Info("OnEnterWorldHandle::" + req.ToString());

        int roleId = req.RoleId;
        int newUnitySessionId = basePackage.UnitySessionId;
        int newGateSessionId = basePackage.GateSessionId;

        // 始终记录最新 Session，供中心服回包时使用（不创建无 MRinfo 的占位 OnlineRole）
        Game_Global.Instance.SetPendingEnterWorld(roleId, newUnitySessionId, newGateSessionId);

        OnlineRole existingOnlineRole = Game_Global.Instance.GetOnlineRoleById(roleId);
        if (existingOnlineRole != null && existingOnlineRole.MRinfo != null)
        {
            LogMsg.Info($"[OnEnterWorldHandle] 玩家 {roleId} 重连，更新 Session。GateSessionId: {existingOnlineRole.GateSessionId} -> {newGateSessionId}");
            existingOnlineRole.unitySessionId = newUnitySessionId;
            existingOnlineRole.GateSessionId = newGateSessionId;
        }
        else if (existingOnlineRole != null)
        {
            LogMsg.Info($"[OnEnterWorldHandle] 玩家 {roleId} 存在无 MRinfo 的脏数据，已清除，等待中心服回包");
            Game_Global.Instance.RemoveOnLineRole(roleId);
        }
        else
        {
            LogMsg.Info($"[OnEnterWorldHandle] 玩家 {roleId} 等待中心服返回 MainRoleInfo 后再加入在线列表");
        }

        serverBase._client.SendData(basePackage);
    }

    // 处理中心服务器的响应
    private void OnUpgradeSkillRetHandle(ServerBase serverBase, BasePackage basePackage)
    {
        try
        {
            LogMsg.Info($"Game_RoleCtrl.OnUpgradeSkillRetHandle: 收到技能升级响应");

            UpgradeSkillRet ret = UpgradeSkillRet.Parser.ParseFrom(basePackage.Data);
            LogMsg.Info($"收到中心服务器响应: 角色{ret.RoleId} 技能{ret.SkillId} 新等级{ret.NewLevel} 剩余技能点{ret.SkillUpPoint}");

            if (ret.CmdCode == CmdCode.Succe)
            {
                // 1. 更新游戏服务器内存数据
                UpdateGameServerData(ret);
            }

            // 2. 通过 GateSessionId 找到网关连接并转发响应
            LogMsg.Info($"准备转发响应到网关服务器");
            Session gateSession = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
            if (gateSession == null)
            {
                LogMsg.Info($"找不到网关Session: GateSessionId={basePackage.GateSessionId}");
                return;
            }

            gateSession.SendData(basePackage);

            LogMsg.Info($"已转发技能升级响应到网关服务器");
        }
        catch (Exception ex)
        {
            LogMsg.Info($"OnUpgradeSkillRetHandle 解析错误: {ex.Message}");
        }
    }

    // 更新游戏服务器内存数据
    private void UpdateGameServerData(UpgradeSkillRet ret)
    {
        try
        {
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(ret.RoleId);
            if (onlineRole == null || onlineRole.MRinfo == null) return;

            // 更新技能点
            onlineRole.MRinfo.SkillUpPoint = ret.SkillUpPoint;

            // 更新技能等级
            if (onlineRole.skillInfo != null && onlineRole.skillInfo.RoleSkillInfoLst != null)
            {
                var skill = onlineRole.skillInfo.RoleSkillInfoLst.FirstOrDefault(s => s.SkillId == ret.SkillId);
                if (skill != null)
                {
                    skill.Level = ret.NewLevel;
                }
                else
                {
                    // 添加新技能
                    onlineRole.skillInfo.RoleSkillInfoLst.Add(new RoleSkillInfo
                    {
                        SkillId = ret.SkillId,
                        Level = ret.NewLevel
                    });
                }
            }

            LogMsg.Info($"更新游戏服务器内存数据: 角色{ret.RoleId} 技能点={ret.SkillUpPoint} 技能{ret.SkillId} 等级={ret.NewLevel}");
        }
        catch (Exception ex)
        {
            LogMsg.Info($"UpdateGameServerData 错误: {ex.Message}");
        }
    }

    // 发送错误响应
    private void SendErrorResponse(ServerBase serverBase, BasePackage basePackage, CmdCode errorCode)
    {
        UpgradeSkillRet ret = new UpgradeSkillRet
        {
            RoleId = 0,
            SkillId = 0,
            CmdCode = errorCode
        };

        BasePackage retPackage = new BasePackage
        {
            ProtoCode = NetDefine.CMD_UpgradeSkillRetCode,
            UnitySessionId = basePackage.UnitySessionId,
            GateSessionId = basePackage.GateSessionId,
            Data = ret.ToByteString()
        };

        serverBase.SendData(retPackage);
    }
    ////角色请求进入游戏世界
    //private void OnEnterWorldHandle(ServerBase serverBase, BasePackage basePackage)
    //{
    //    EnterWorldReq req = EnterWorldReq.Parser.ParseFrom(basePackage.Data);
    //    //把收到的数据发送给中心服务器

    //    serverBase._client.SendData(basePackage);
    //    LogMsg.Info("OnEnterWorldHandle::" + req.ToString());

    //}
}
