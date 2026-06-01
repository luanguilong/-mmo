using cfg;
using MySqlX.XDevAPI;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CenterServer
{
    internal class CenterApp
    {
        static void Main(string[] args)
        {
            //开启服务器
            NetServer server = new NetServer(null);
            server.StartServer(NetDefine.IPHost, NetDefine.CenterServerPort);
            //初始化数据库
            SqlSugarClient db = DBMgr.Instance.InitDB();

            LubanMGR.Instance.Init();
            Center_Global.Instance.Init();

            //Dictionary<int, Skillinfo> dic = LubanMGR.Instance.GetSkillInfos();
            //foreach (var item in dic)
            //{
            //    LogMsg.Info("Skillinfo:" + item.Value.ToString());
            //}
            Center_LoginCtrl loginCtrl = new Center_LoginCtrl(new LoginModle(db));
            Center_RoleCtrl roleCtrl = new Center_RoleCtrl(new Center_RoleModel(db));


            //注册指令集
            server.RegistCommand(NetDefine.CMD_RegistCode, loginCtrl);//注册接口
            server.RegistCommand(NetDefine.CMD_LoginCode, loginCtrl);//登录接口
            server.RegistCommand(NetDefine.CMD_GetServerListCode, loginCtrl);//获取服务器列表接口
            server.RegistCommand(NetDefine.CMD_LoginGameServerCode, loginCtrl);//登录游戏服务器接口指令集
            server.RegistCommand(NetDefine.CMD_CreateRoleCode, loginCtrl);//创建角色接口指令集
            server.RegistCommand(NetDefine.CMD_StartGameCode, loginCtrl);


            server.RegistCommand(NetDefine.CMD_UpdateRoleInfoCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_UpdateRoleSkillInfoCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_UpdateRoleWearEquipInfoCode, loginCtrl);
            server.RegistCommand(NetDefine.CMD_UpdateRoleKnapsackInfoCode, loginCtrl);

            server.RegistCommand(NetDefine.CMD_EnterWorldCode, roleCtrl);//角色进入游戏世界请求指令集
            server.RegistCommand(NetDefine.CMD_UpgradeSkillReqCode, roleCtrl);

            while (true)
            {
                Thread.Sleep(1);
            }

        }
    }
}
