using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _04_GateServer
{
    internal class GateApp
    {
        static void Main(string[] args)
        {

            //网关服务器，去连接游戏逻辑服务器
            NetClient client = new NetClient(NetDefine.IPHost, NetDefine.GameServerPort, ClientType.GateServer);
            client.StartConnect();

            //游戏逻辑服务器，开启服务器
            NetServer server = new NetServer(client);
            server.StartServer(NetDefine.IPHost, NetDefine.GateServerPort);

            Gate_LoginCtrl loginCtrl = new Gate_LoginCtrl();
            Gate_RoleCtrl roleCtrl = new Gate_RoleCtrl();
            Gate_SyncCtrl syncCtrl = new Gate_SyncCtrl();

            //注册指令集
            //登录相关指令注册
            server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);

            client.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);

            //角色相关指令注册
            server.RegistCommand(NetDefine.CMD_EnterWorldCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleBuyItemCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleKnapsackSlotMoveCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleKnapsackItemSplitCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleKnapsackClearUpCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RolePutOnEquipCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleUnloadEquipCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleMoveCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_SyncOtherRoleChangState, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleChangStateCOde, roleCtrl);
            server.RegistCommand(NetDefine.CMD_UpgradeSkillReqCode, roleCtrl);  // 客户端→网关

            client.RegistCommand(NetDefine.CMD_RoleUnloadEquipCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RolePutOnEquipCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackClearUpCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackItemSplitCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackSlotMoveCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleBuyItemCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleSkillInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleWearEquipInfoCode, roleCtrl);

            client.RegistCommand(NetDefine.CMD_EnterWorldCode, roleCtrl);

            client.RegistCommand(NetDefine.CMD_UpgradeSkillRetCode, roleCtrl);

            //同步相关指令注册
            client.RegistCommand(NetDefine.CMD_SyncRoleEnterWorld, syncCtrl);
            client.RegistCommand(NetDefine.CMD_SyncOtherOnlineRole, syncCtrl);
            client.RegistCommand(NetDefine.CMD_SyncOtherRoleMove, syncCtrl);
            client.RegistCommand(NetDefine.CMD_SyncOtherRoleChangState, syncCtrl);
            client.RegistCommand(NetDefine.CMD_SyncOtherRoleExitGame, syncCtrl);
            //怪兽相关指令集
            client.RegistCommand(NetDefine.CMD_MonsterGenerateCode, syncCtrl);
            client.RegistCommand(NetDefine.CMD_MonsterRemoveCode, syncCtrl);
            client.RegistCommand(NetDefine.CMD_MonsterRandMoveCode, syncCtrl);
            client.RegistCommand(NetDefine.CMD_MonsterIdleStateCode, syncCtrl);
            client.RegistCommand(NetDefine.CMD_SyncMonsterRandWalkCode, syncCtrl);
            client.RegistCommand(NetDefine.CMD_SyncMonsterAttackCode, syncCtrl);

            while (true)
            {
                Thread.Sleep(1);
            }
        }
    }
}
