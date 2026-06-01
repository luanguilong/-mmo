using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//服务端存储的在线玩家
internal class OnlineRole
{
    //unity端用户 网关服务器连接的sesion id
    public int unitySessionId { get; set; }

    public int GateSessionId { get; set; }

    //当前玩家
    public MainRoleInfo MRinfo { get; set; }

    public RoleSkillInfoRet skillInfo { get; set; }

    public RoleKnapsackInfoRet KnapsackInfo { get; set; }

    public RoleWearEquipInfoRet WearEquipInfo { get; set; }
}

