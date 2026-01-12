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
        //获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

        //循环所有在线玩家，进行数据同步
        foreach (var item in onlineRoleDic)
        {
            //跳过当前玩家
            if (item.Value.MRinfo.BaseInfo.RoleId == CurrRole.BaseInfo.RoleId)
            {
                return;
            }

            //判断其他玩家和当前玩家是否在同一场景中
            if (item.Value.MRinfo.BaseInfo.MapId != CurrRole.BaseInfo.MapId)
            {
                return;
            }

            //判断其他玩家和当前玩家,距离是否大于80
            if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), CurrRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                return;
            }

            //开始同步
            Session session = SessionMgr.Instance.GetSession(item.Value.GetSessionId);
            session.SendData(item.Value.unitySessionId, NetDefine.CMD_SyncRoleEnterWorld, CurrRole.BaseInfo.ToByteString());
        }
    }


    //角色进入游戏世界后，同步其他玩家数据给当前玩家
    public void otherOnlineRoleBC(ServerBase serverBase, BasePackage basePackage, MainRoleInfo CurrRole)
    {
        //获取所有在线玩家
        Dictionary<int, OnlineRole> onlineRoleDic = Game_Global.Instance.GetOnlineRole();
        LogMsg.Info("所有在线玩家数量::" + onlineRoleDic.Count);

        //循环所有在线玩家，进行数据同步
        foreach (var item in onlineRoleDic)
        {
            //跳过当前玩家
            if (item.Value.MRinfo.BaseInfo.RoleId == CurrRole.BaseInfo.RoleId)
            {
                return;
            }

            //判断其他玩家和当前玩家是否在同一场景中
            if (item.Value.MRinfo.BaseInfo.MapId != CurrRole.BaseInfo.MapId)
            {
                return;
            }

            //判断其他玩家和当前玩家,距离是否大于80
            if (Vector3.Distance(item.Value.MRinfo.BaseInfo.Pos.ToVector3(), CurrRole.BaseInfo.Pos.ToVector3()) > 80)
            {
                return;
            }

            //开始同步
            serverBase.SendData(basePackage, NetDefine.CMD_SyncOtherOnlineRole, item.Value.MRinfo.BaseInfo.ToByteString());
        }
    }
}

