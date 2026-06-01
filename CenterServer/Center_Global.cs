using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Center_Global : Singleton<Center_Global>
{
    //用于存储所有开始游戏的角色信息
    private Dictionary<int, MainRoleInfo> _roleInfoDic;
    //用于存储所有登录了的用户
    public List<int> _acctLst;

    public void Init()
    {
        _roleInfoDic = new Dictionary<int, MainRoleInfo>();
        _acctLst = new List<int>();
    }

    public void AddRole(int roleId, MainRoleInfo roleInfo)
    {
        _roleInfoDic[roleId] = roleInfo;
    }

    public void RemoveRole(int roleId)
    {
        if (_roleInfoDic.ContainsKey(roleId))
        {
            _roleInfoDic.Remove(roleId);
        }
    }

    public MainRoleInfo GetRoleById(int roleId)
    {
        if (_roleInfoDic.ContainsKey(roleId))
        {
            return _roleInfoDic[roleId];
        }
        return null;
    }

    public Dictionary<int, MainRoleInfo> GetRole()
    {
        return _roleInfoDic;
    }
}

