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

        }
    }
    //角色进入游戏世界请求
    private void OnEnterWorldHandle(ServerBase serverBase, BasePackage basePackage)
    {
        EnterWorldReq req = EnterWorldReq.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnEnterWorldHandle::req" + req.ToString());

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

