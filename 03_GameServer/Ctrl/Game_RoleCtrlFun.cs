using cfg;
using Google.Protobuf;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Game_RoleCtrlFun : Singleton<Game_RoleCtrlFun>
{
    internal void RoleBuyItem(ServerBase serverBase, BasePackage basePackage, RoleBuyItemReq req)
    {
        if (req == null) { return; }

        RoleBuyItemRet ret = new RoleBuyItemRet();
        //获取当前购买商品的角色的信息
        OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
        if (onlineRole != null)
        {
            //2.获取物品信息
            ItemInfo itemInfo = LubanMGR.Instance.GetItemInfoById(req.ItemId);
            if (itemInfo != null)
            {
                //3.判断角色的金币是否足够购买
                if (onlineRole.MRinfo.Money >= itemInfo.Price * req.Count)
                {
                    RoleKnapsackSlot roleKnapsackSlot = null;
                    //4.查询背包信息
                    RepeatedField<RoleKnapsackSlot> roleKnapsackSlots = onlineRole.KnapsackInfo.RoleKnapsackSlotLst;
                    for (int i = 0; i < roleKnapsackSlots.Count; i++)
                    {
                        //5.判断背包是否有空位
                        if (roleKnapsackSlots[i].Count == 0)
                        {
                            roleKnapsackSlots[i].Count = req.Count;
                            roleKnapsackSlots[i].ItemId = itemInfo.Id;
                            roleKnapsackSlot = roleKnapsackSlots[i];
                            break;
                        }
                    }
                    if (roleKnapsackSlot != null)
                    {
                        //购买成功
                        //6.扣除角色的金币
                        onlineRole.MRinfo.Money -= itemInfo.Price * req.Count;
                        //7.返回购买成功结果
                        ret.Money = onlineRole.MRinfo.Money;
                        ret.CmdCode = CmdCode.Succe;
                        ret.KnapsackSlot = roleKnapsackSlot;
                        LogMsg.Info(req.RoleId + " buy itemId:" + req.ItemId + " success");
                    }
                    else
                    {
                        //背包满了
                        ret.CmdCode = CmdCode.KnapsackFull;
                        LogMsg.Info("RoleBuyItem:: roleId:" + req.RoleId + " knapsack full, can't buy itemId:" + req.ItemId);
                    }
                }
                else
                {
                    ret.CmdCode = CmdCode.MoneyDeficit;
                    LogMsg.Info("RoleBuyItem:: roleId:" + req.RoleId + " gold not enough to buy itemId:" + req.ItemId);
                }
            }
            else
            {
                ret.CmdCode = CmdCode.RoleNoExist;
                LogMsg.Info("RoleBuyItem:: item no exist,itemId:" + req.ItemId);
            }
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNoExist;//角色不存在
            LogMsg.Info("RoleBuyItem:: no onlineRole for roleId:" + req.RoleId);
            return;
        }
        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        session.SendData(basePackage, NetDefine.CMD_RoleBuyItemCode, ret.ToByteString());
    }
}

