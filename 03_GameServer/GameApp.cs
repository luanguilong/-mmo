using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _03_GameServer
{
    internal class GameApp
    {
        static void Main(string[] args)
        {

            //游戏逻辑客户端器 去连接中心服务器
            NetClient client = new NetClient(NetDefine.IPHost, NetDefine.CenterServerPort, ClientType.GameServer);
            client.OnConnSucceed = () =>
            {
                Console.WriteLine("连接中心服务器成功");
            };
            client.OnConnFailed = () =>
            {
                Console.WriteLine("连接中心服务器失败，5秒后重试...");
                Thread.Sleep(5000);
                client.StartConnect();
            };

            client.StartConnect();

            //游戏逻辑服务器，开启服务器
            NetServer server = new NetServer(client);
            server.StartServer(NetDefine.IPHost, NetDefine.GameServerPort);

            Game_Global.Instance.Init();
            LubanMGR.Instance.Init();
            MonsterMGR monsterMGR = new MonsterMGR();
            monsterMGR.init();

            Game_LoginCtrl loginCtrl = new Game_LoginCtrl();
            Game_RoleCtrl roleCtrl = new Game_RoleCtrl();
            //注册指令集
            server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_RoleExitGameCode, loginCtrl);

            client.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);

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
            server.RegistCommand(NetDefine.CMD_UpgradeSkillReqCode, roleCtrl);

            client.RegistCommand(NetDefine.CMD_RoleSkillInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleWearEquipInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_EnterWorldCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_UpgradeSkillRetCode, roleCtrl);

            while (true)
            {
                monsterMGR.UPdate();
                Thread.Sleep(10);
            }
        }
    }
}
