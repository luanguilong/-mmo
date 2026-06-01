using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Center_RoleCtrl : IContainer
{
    private Center_RoleModel _roleModle;
    public Center_RoleCtrl(Center_RoleModel roleModle)
    {
        _roleModle = roleModle;
    }
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {

    }

    public void OnInit()
    {

    }
    //中心服务器，接受到游戏服务器发来的数据请求
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_EnterWorldCode:
                OnEnterWorldHandle(serverBase, basePackage);
                break;

            case NetDefine.CMD_UpgradeSkillReqCode:
                OnUpgradeSkillReqHandle(serverBase, basePackage);
                break;
        }
    }
    // 处理技能升级请求
    private void OnUpgradeSkillReqHandle(ServerBase serverBase, BasePackage basePackage)
    {
        try
        {
            Console.WriteLine($"[Center_RoleCtrl] 收到技能升级请求");

            UpgradeSkillReq req = UpgradeSkillReq.Parser.ParseFrom(basePackage.Data);
            Console.WriteLine($"[Center_RoleCtrl] 解析请求: 角色{req.RoleId} 技能{req.SkillId}");

            // 调用技能升级逻辑
            UpgradeSkillRet ret = _roleModle.UpgradeRoleSkill(req);

            // 返回响应
            BasePackage retPackage = new BasePackage
            {
                ProtoCode = NetDefine.CMD_UpgradeSkillRetCode,
                UnitySessionId = basePackage.UnitySessionId,
                GateSessionId = basePackage.GateSessionId,
                Data = ret.ToByteString()
            };

            serverBase.SendData(retPackage);

            Console.WriteLine($"[Center_RoleCtrl] 已发送技能升级响应: 角色{ret.RoleId} 技能{ret.SkillId} 新等级{ret.NewLevel}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Center_RoleCtrl] 处理技能升级异常: {ex.Message}\n{ex.StackTrace}");
        }
    }

    //角色进入游戏世界请求
    private void OnEnterWorldHandle(ServerBase serverBase, BasePackage basePackage)
    {
        EnterWorldReq req = EnterWorldReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnEnterWorldHandle::req" + req.ToString());


        MainRoleInfo mrInfo = Center_Global.Instance.GetRoleById(req.RoleId);
        if (mrInfo != null)
        {
            //返回当前角色的信息数据到游戏服务器，然后在游戏服务器，把这个角色信息存储起来，就可以进行同步或者其他操作
            serverBase.SendData(basePackage, NetDefine.CMD_EnterWorldCode, mrInfo.ToByteString());

            //返回角色的技能信息

            RoleSkillInfoRet ret = _roleModle.RoleSkillInfo(req);
            LogMsg.Info("OnEnterWorldHandle::ret" + req.ToString());
            serverBase.SendData(basePackage, NetDefine.CMD_RoleSkillInfoCode, ret.ToByteString());

            //返回角色背包数据
            RoleKnapsackInfoRet knapsackInfoRet = _roleModle.RoleKnapsackInfo(req);
            LogMsg.Info("OnEnterWorldHandle::knapsackInfoRet" + knapsackInfoRet.ToString());
            serverBase.SendData(basePackage, NetDefine.CMD_RoleKnapsackInfoCode, knapsackInfoRet.ToByteString());

            //返回角色穿戴信息
            RoleWearEquipInfoRet roleWearEquipInfoRet = _roleModle.RoleWearEquipInfo(req);
            LogMsg.Info("OnEnterWorldHandle::roleWearEquipInfoRet" + roleWearEquipInfoRet.ToString());
            serverBase.SendData(basePackage, NetDefine.CMD_RoleWearEquipInfoCode, roleWearEquipInfoRet.ToByteString());


        }
    }
}

