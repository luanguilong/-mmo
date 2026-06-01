using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

//在游戏世界中进行广播，同步
internal class Game_WorldBC : Singleton<Game_WorldBC>
{
    //角色进入游戏世界后，进行同步
    public void RoleEntterWorldBC(MainRoleInfo CurrRole)
    {
        try
        {
            //获取所有在线玩家
            Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
            LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

            //循环所有在线玩家，进行数据同步
            foreach (var item in onlineRoleDic)
            {
                if (item.Value?.MRinfo?.BaseInfo == null)
                {
                    continue;
                }

                //跳过当前玩家
                if (item.Value.MRinfo.BaseInfo.RoleId == CurrRole.BaseInfo.RoleId)
                {
                    continue;
                }

                //判断其他玩家和当前玩家是否在同一场景中
                if (item.Value.MRinfo.BaseInfo.MapId != CurrRole.BaseInfo.MapId)
                {
                    continue;
                }

                //判断其他玩家和当前玩家,距离是否大于80
                if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), CurrRole.BaseInfo.Pos.ToVector3()) > 800)
                {
                    continue;
                }

                //开始同步
                Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
                if (session == null)
                {
                    LogMsg.Info($"RoleEntterWorldBC 无法获取 Session, GateSessionId={item.Value.GateSessionId}, RoleId={item.Value.MRinfo.BaseInfo.RoleId}");
                    continue;
                }
                session.SendData(item.Value.unitySessionId, NetDefine.CMD_SyncRoleEnterWorld, CurrRole.BaseInfo.ToByteString());
            }
        }
        catch (Exception ex)
        {
            LogMsg.Info($"RoleEntterWorldBC 异常: {ex.Message}");
        }
    }


    //角色进入游戏世界后，同步其他玩家数据给当前玩家
    public void otherOnlineRoleBC(ServerBase serverBase, BasePackage basePackage, MainRoleInfo CurrRole)
    {
        if (basePackage == null || CurrRole?.BaseInfo == null)
        {
            return;
        }

        if (serverBase == null)
        {
            serverBase = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        }
        if (serverBase == null)
        {
            LogMsg.Info($"otherOnlineRoleBC 找不到 Gate Session, GateSessionId={basePackage.GateSessionId}");
            return;
        }

        //获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

        //循环所有在线玩家，进行数据同步
        foreach (var item in onlineRoleDic)
        {
            if (item.Value?.MRinfo?.BaseInfo == null)
            {
                continue;
            }

            //跳过当前玩家
            if (item.Value.MRinfo.BaseInfo.RoleId == CurrRole.BaseInfo.RoleId)
            {
                continue;
            }

            //判断其他玩家和当前玩家是否在同一场景中
            if (item.Value.MRinfo.BaseInfo.MapId != CurrRole.BaseInfo.MapId)
            {
                continue;
            }

            //判断其他玩家和当前玩家,距离是否大于80
            if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), CurrRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //开始同步
            serverBase.SendData(basePackage, NetDefine.CMD_SyncOtherOnlineRole, item.Value.MRinfo.BaseInfo.ToByteString());
        }
    }
    //角色移动，同步广播给其他玩家
    internal void RoleMoveWorldBC(MainRoleInfo CurrRole, RoleMoveReq req)
    {

        //获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

        //循环所有在线玩家，进行数据同步
        foreach (var item in onlineRoleDic)
        {
            if (item.Value?.MRinfo?.BaseInfo == null)
            {
                continue;
            }

            //跳过当前玩家
            if (item.Value.MRinfo.BaseInfo.RoleId == CurrRole.BaseInfo.RoleId)
            {
                continue;
            }

            //判断其他玩家和当前玩家是否在同一场景中
            if (item.Value.MRinfo.BaseInfo.MapId != CurrRole.BaseInfo.MapId)
            {
                continue;
            }

            //判断其他玩家和当前玩家,距离是否大于80
            if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), CurrRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //把移动的当家的位置信息数据同步给当前玩家
            OtherRoleMoveRet ret = new OtherRoleMoveRet()
            {
                RoleId = req.RoleId,
                PosX = req.PosX,
                PosY = req.PosY,
                PosZ = req.PosZ,
                RotateY = req.RotateY,
                ServerTime = req.ServerTime,

            };


            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            if (session == null)
            {
                LogMsg.Info($"无法获取 Session，SessionId: {item.Value.GateSessionId}, RoleId: {item.Value.MRinfo.BaseInfo.RoleId}");
                continue;  // 跳过这个玩家
            }
            session.SendData(item.Value.unitySessionId, NetDefine.CMD_SyncOtherRoleMove, ret.ToByteString());
        }
    }
    //同步角色状态信息
    internal void RoleChangStateWorldBC(MainRoleInfo mrinfo, RoleChangStateReq req)
    {
        //获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

        //循环所有在线玩家，进行数据同步
        foreach (var item in onlineRoleDic)
        {
            if (item.Value?.MRinfo?.BaseInfo == null)
            {
                continue;
            }

            //跳过当前玩家
            if (item.Value.MRinfo.BaseInfo.RoleId == mrinfo.BaseInfo.RoleId)
            {
                continue;
            }

            //判断其他玩家和当前玩家是否在同一场景中
            if (item.Value.MRinfo.BaseInfo.MapId != mrinfo.BaseInfo.MapId)
            {
                continue;
            }

            //判断其他玩家和当前玩家,距离是否大于80
            if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), mrinfo.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //把改变状态的玩家的位置信息数据同步给当前玩家
            OtherChangStateRet ret = new OtherChangStateRet()
            {
                RoleId = req.RoleId,
                State = req.State,

            };

            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            if (session == null)
            {
                LogMsg.Info($"RoleChangStateWorldBC 无法获取 Session, GateSessionId={item.Value.GateSessionId}, RoleId={item.Value.MRinfo.BaseInfo.RoleId}");
                continue;
            }
            session.SendData(item.Value.unitySessionId, NetDefine.CMD_SyncOtherRoleChangState, ret.ToByteString());
        }
    }
    //同步角色退出游戏
    internal void RoleExitGameWorldBC(MainRoleInfo mrinfo)
    {
        //获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

        //循环所有在线玩家，进行数据同步
        foreach (var item in onlineRoleDic)
        {
            if (item.Value?.MRinfo?.BaseInfo == null)
            {
                continue;
            }

            //跳过当前玩家
            if (item.Value.MRinfo.BaseInfo.RoleId == mrinfo.BaseInfo.RoleId)
            {
                continue;
            }

            //判断其他玩家和当前玩家是否在同一场景中
            if (item.Value.MRinfo.BaseInfo.MapId != mrinfo.BaseInfo.MapId)
            {
                continue;
            }

            //判断其他玩家和当前玩家,距离是否大于80
            if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), mrinfo.BaseInfo.Pos.ToVector3()) > 80)
            {
                continue;
            }

            //把退出游戏的玩家的位置信息数据同步给当前玩家
            OtherRoleExitGameRet ret = new OtherRoleExitGameRet()
            {
                RoleId = mrinfo.BaseInfo.RoleId,
            };


            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GateSessionId);
            if (session == null)
            {
                LogMsg.Info($"RoleExitGameWorldBC 无法获取 Session, GateSessionId={item.Value.GateSessionId}, RoleId={item.Value.MRinfo.BaseInfo.RoleId}");
                continue;
            }
            session.SendData(item.Value.unitySessionId, NetDefine.CMD_SyncOtherRoleExitGame, ret.ToByteString());
        }
    }
}

