using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Game_Global : Singleton<Game_Global>
{
    //用于存储所有在线玩家的集合
    private Dictionary<int, OnlineRole> _onlineRoleDic;
    public void Init()
    {
        _onlineRoleDic = new Dictionary<int, OnlineRole>();
    }

    public void AddOnLineRole(int roleId, OnlineRole onlineRole)
    {
        _onlineRoleDic[roleId] = onlineRole;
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
        if (_onlineRoleDic.ContainsKey(roleId))
        {
            return _onlineRoleDic[roleId];
        }
        return null;
    }

    public Dictionary<int, OnlineRole> GetOnlineRole()
    {
        return _onlineRoleDic;
    }
}

