using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal struct PendingEnterWorldSession
{
    public int UnitySessionId;
    public int GateSessionId;
}

internal class Game_Global : Singleton<Game_Global>
{
    //用于存储所有在线玩家的集合
    private Dictionary<int, OnlineRole> _onlineRoleDic;
    //进世界请求到达时暂存 Session，等中心服回包后再创建 OnlineRole
    private Dictionary<int, PendingEnterWorldSession> _pendingEnterWorldDic;

    public void Init()
    {

        _onlineRoleDic = new Dictionary<int, OnlineRole>();
        _pendingEnterWorldDic = new Dictionary<int, PendingEnterWorldSession>();
    }

    public void SetPendingEnterWorld(int roleId, int unitySessionId, int gateSessionId)
    {
        _pendingEnterWorldDic[roleId] = new PendingEnterWorldSession
        {
            UnitySessionId = unitySessionId,
            GateSessionId = gateSessionId,
        };
    }

    public PendingEnterWorldSession? TakePendingEnterWorld(int roleId)
    {
        if (_pendingEnterWorldDic.TryGetValue(roleId, out PendingEnterWorldSession pending))
        {
            _pendingEnterWorldDic.Remove(roleId);
            return pending;
        }
        return null;
    }

    public void AddOnLineRole(int roleId, OnlineRole onlineRole)
    {
        LogMsg.Info($"=== Game_Global.AddOnLineRole ===");
        LogMsg.Info($"添加角色: RoleId={roleId}");
        LogMsg.Info($"OnlineRole.unitySessionId: {onlineRole.unitySessionId}");
        LogMsg.Info($"OnlineRole.GateSessionId: {onlineRole.GateSessionId}");

        // 保存到在线角色字典
        if (!_onlineRoleDic.ContainsKey(roleId))
        {
            _onlineRoleDic[roleId] = onlineRole;
            LogMsg.Info($"添加成功，当前在线角色: {_onlineRoleDic.Count}个");
        }
        else
        {
            LogMsg.Info($"角色已存在，更新数据");
            _onlineRoleDic[roleId] = onlineRole;
        }
        //   _onlineRoleDic[roleId] = onlineRole;
    }

    public void RemoveOnLineRole(int roleId)
    {

        if (_onlineRoleDic.ContainsKey(roleId))
        {
            _onlineRoleDic.Remove(roleId);
        }
    }

    public OnlineRole GetOnlineRoleById(int roleId)
    {
        LogMsg.Info($"=== Game_Global.GetOnlineRoleById ===");
        LogMsg.Info($"查找roleId: {roleId}");

        var onlineRoles = GetOnlineRole();
        if (onlineRoles.ContainsKey(roleId))
        {
            LogMsg.Info($"找到在线角色: {roleId}");
            return onlineRoles[roleId];
        }

        LogMsg.Info($"给定关键字不在字典中: roleId={roleId}");
        LogMsg.Info($"当前在线角色ID: {string.Join(", ", onlineRoles.Keys)}");
        return null;
        //if (_onlineRoleDic.ContainsKey(roleId))
        //{
        //    return _onlineRoleDic[roleId];
        //}
        //return null;
    }

    public Dictionary<int, OnlineRole> GetOnlineRole()
    {

        return _onlineRoleDic;
    }


}

