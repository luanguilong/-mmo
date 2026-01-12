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
            //注册指令集
            server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);

            client.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);
            client.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);


            server.RegistCommand(NetDefine.CMD_EnterWorldCode, roleCtrl);
            server.RegistCommand(NetDefine.CMD_RoleBuyItemCode, roleCtrl);

            client.RegistCommand(NetDefine.CMD_RoleBuyItemCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleSkillInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleKnapsackInfoCode, roleCtrl);
            client.RegistCommand(NetDefine.CMD_SyncRoleEnterWorld, roleCtrl);
            client.RegistCommand(NetDefine.CMD_SyncOtherOnlineRole, roleCtrl);
            client.RegistCommand(NetDefine.CMD_RoleWearEquipInfoCode, roleCtrl);
            while (true)
            {
                Thread.Sleep(1);
            }
        }
    }
}
