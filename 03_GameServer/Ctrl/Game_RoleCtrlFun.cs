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
    /// <summary>
    /// 角色升级技能
    /// </summary>
    public void RoleUpgradeSkill(ServerBase serverBase, BasePackage basePackage, UpgradeSkillReq req)
    {
        LogMsg.Info($"RoleUpgradeSkill:: 角色{req.RoleId} 请求升级技能{req.SkillId}");

        UpgradeSkillRet ret = new UpgradeSkillRet
        {
            RoleId = req.RoleId,
            SkillId = req.SkillId,
            CmdCode = CmdCode.Succe
        };

        try
        {
            // 1. 获取在线角色
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole == null)
            {
                ret.CmdCode = CmdCode.RoleNoExist;
                SendResponse(serverBase, basePackage, ret);
                return;
            }

            LogMsg.Info($"RoleUpgradeSkill: 找到在线角色, RoleId={req.RoleId}");

            // 2. 获取角色数据
            MainRoleInfo roleData = onlineRole.MRinfo;
            if (roleData == null)
            {
                ret.CmdCode = CmdCode.RoleNoExist;
                SendResponse(serverBase, basePackage, ret);
                return;
            }

            LogMsg.Info($"RoleUpgradeSkill: 角色数据获取成功, 技能点={roleData.SkillUpPoint}");

            // 3. 检查技能点是否足够
            if (roleData.SkillUpPoint < 1)
            {
                ret.CmdCode = CmdCode.SkillPointNotEnough;
                SendResponse(serverBase, basePackage, ret);
                return;
            }

            // 4. 调用中心服务器更新数据库
            LogMsg.Info($"RoleUpgradeSkill: 调用中心服务器更新数据库");

            // 转发请求到中心服务器
            if (serverBase._client != null)
            {
                // 需要保存原始的basePackage，以便在收到响应时能找到对应的网关服务器Session
                // 这里我们只需要确保GateSessionId被传递

                // 创建新的BasePackage转发到中心服务器
                BasePackage forwardPackage = new BasePackage
                {
                    ProtoCode = basePackage.ProtoCode,
                    UnitySessionId = basePackage.UnitySessionId,
                    GateSessionId = basePackage.GateSessionId, // 传递GateSessionId
                    Data = basePackage.Data
                };

                // 转发到中心服务器
                serverBase._client.SendData(forwardPackage);
                LogMsg.Info($"已转发到中心服务器, GateSessionId={basePackage.GateSessionId}");
            }
            else
            {
                ret.CmdCode = CmdCode.ServerError;
                SendResponse(serverBase, basePackage, ret);
                LogMsg.Info($"错误: 连接中心服务器的客户端为空");
            }
        }
        catch (Exception ex)
        {
            LogMsg.Info($"RoleUpgradeSkill 错误: {ex.Message}");
            ret.CmdCode = CmdCode.ServerError;
            SendResponse(serverBase, basePackage, ret);
        }
    }

    /// <summary>
    /// 发送响应到网关
    /// </summary>
    private void SendResponse(ServerBase serverBase, BasePackage reqPackage, IMessage response)
    {
        try
        {
            LogMsg.Info($"SendResponse: 开始发送响应, 请求协议码={reqPackage.ProtoCode}");

            BasePackage retPackage = new BasePackage
            {
                ProtoCode = NetDefine.CMD_UpgradeSkillRetCode, // 使用固定的响应协议码
                UnitySessionId = reqPackage.UnitySessionId,
                GateSessionId = reqPackage.GateSessionId,
                Data = response.ToByteString()
            };

            LogMsg.Info($"SendResponse: 构造响应包, 协议码={retPackage.ProtoCode}");

            serverBase.SendData(retPackage);
            LogMsg.Info($"SendResponse: 响应发送成功");
        }
        catch (Exception ex)
        {
            LogMsg.Info($"SendResponse 错误: {ex.Message}");
        }
    }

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
                    //找到空的背包格子
                    RoleKnapsackSlot emptySlot = GetEmptyKnapsackSlot(onlineRole.KnapsackInfo);
                    if (emptySlot != null)
                    {
                        emptySlot.Count = req.Count;
                        emptySlot.ItemId = itemInfo.Id;
                        onlineRole.MRinfo.Money -= itemInfo.Price * req.Count;
                        ret.Money = onlineRole.MRinfo.Money;
                        ret.KnapsackSlot = emptySlot;
                        LogMsg.Info(req.RoleId + " buy itemId:" + req.ItemId + " success");

                    }
                    else
                    {
                        //背包满了
                        ret.CmdCode = CmdCode.KnapsackFull;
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

    //获取空的背包格子
    private RoleKnapsackSlot GetEmptyKnapsackSlot(RoleKnapsackInfoRet knapsackInfo)
    {
        for (int i = 0; i < knapsackInfo.RoleKnapsackSlotLst.Count; i++)
        {
            if (knapsackInfo.RoleKnapsackSlotLst[i].Count == 0)//找到第一个空的背包格子对象
            {
                return knapsackInfo.RoleKnapsackSlotLst[i];
            }
        }
        return null;
    }
    //角色背包物品拆分
    internal void RoleKnapsackItemSplit(ServerBase serverBase, BasePackage basePackage, knapsackItemSplitReq req)
    {

        RoleKnapsackInfoRet ret = new RoleKnapsackInfoRet();

        if (req != null)
        {
            //1.获取当前操作的角色信息
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null)
            {
                //2.获取背包格子
                RoleKnapsackSlot sliptSlot = onlineRole.KnapsackInfo.RoleKnapsackSlotLst[req.SlotNo];//要拆分的格子
                //找到当前背包格子下物品数据                                                                                 //3.找到当前背包格子下物品数据
                ItemInfo itemInfo = LubanMGR.Instance.GetItemInfoById(sliptSlot.ItemId);
                if (itemInfo.BCanBeStacked == 1 && sliptSlot.Count >= 2)
                {
                    //4.拆分
                    //找到空的背包格子
                    RoleKnapsackSlot emptySlot = GetEmptyKnapsackSlot(onlineRole.KnapsackInfo);
                    if (emptySlot != null)
                    {
                        emptySlot.Count = 1;
                        emptySlot.ItemId = sliptSlot.ItemId;

                        sliptSlot.Count -= 1;

                        ret.RoleKnapsackSlotLst.Add(emptySlot);
                        ret.RoleKnapsackSlotLst.Add(sliptSlot);
                    }
                    else
                    {
                        ret.CmdCode = CmdCode.KnapsackFull;
                    }
                }
                else
                {
                    ret.CmdCode = CmdCode.ReqParamError;
                }

            }
            else
            {
                ret.CmdCode = CmdCode.RoleNoExist;
            }
        }
        else
        {
            ret.CmdCode = CmdCode.ReqParamError;
        }

        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        session.SendData(basePackage, NetDefine.CMD_RoleKnapsackItemSplitCode, ret.ToByteString());
    }

    //角色背包格子移动
    internal void RoleKnapsackSlotMove(ServerBase serverBase, BasePackage basePackage, knapsackSlotMoveReq req)
    {
        RoleKnapsackInfoRet ret = new RoleKnapsackInfoRet();
        if (req != null)
        {
            //获取当前操作的角色信息
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null)
            {
                //获取背包格子
                RoleKnapsackSlot dragSlot = onlineRole.KnapsackInfo.RoleKnapsackSlotLst[req.DragSlotNo];//要拖动的格子
                RoleKnapsackSlot targeSlot = onlineRole.KnapsackInfo.RoleKnapsackSlotLst[req.TargetSlotNo];//要放下的格子

                LogMsg.Info("onlineRole.knapsackinfo" + onlineRole.KnapsackInfo.ToString());
                //目标格子是否有数据
                if (targeSlot.Count > 0)
                {
                    //判断是否可以叠加
                    ItemInfo itemInfo = LubanMGR.Instance.GetItemInfoById(dragSlot.ItemId);

                    if (itemInfo.BCanBeStacked == 1)//可以
                    {
                        //拖拽格子和目标格子是否同一物品
                        if (dragSlot.ItemId == targeSlot.ItemId)
                        {
                            targeSlot.Count += dragSlot.Count;
                            dragSlot.Count = 0;
                            dragSlot.ItemId = 0;
                        }
                        else
                        {
                            SwopItem(ref dragSlot, ref targeSlot);
                            //交互数据
                        }
                    }
                    else
                    {
                        SwopItem(ref dragSlot, ref targeSlot);
                        //交互数据
                    }
                }
                else
                {
                    //交互数据
                    SwopItem(ref dragSlot, ref targeSlot);
                }
                LogMsg.Info("onlineRole.knapsackinfo" + onlineRole.KnapsackInfo.ToString());
                ret.RoleKnapsackSlotLst.Add(dragSlot);
                ret.RoleKnapsackSlotLst.Add(targeSlot);
            }
            else
            {
                ret.CmdCode = CmdCode.RoleNoExist;
            }
        }
        else
        {
            ret.CmdCode = CmdCode.ReqParamError;
        }

        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        session.SendData(basePackage, NetDefine.CMD_RoleKnapsackSlotMoveCode, ret.ToByteString());
    }
    //交换数据
    private void SwopItem(ref RoleKnapsackSlot dragSlot, ref RoleKnapsackSlot targeSlot)
    {
        int tempCount = dragSlot.Count;
        int tempItemId = dragSlot.ItemId;

        dragSlot.Count = targeSlot.Count;
        dragSlot.ItemId = targeSlot.ItemId;

        targeSlot.Count = tempCount;
        targeSlot.ItemId = tempItemId;

    }
    //角色背包清理
    internal void RoleknapsackClearUp(ServerBase serverBase, BasePackage basePackage, KnapsackClearUpReq req)
    {
        RoleKnapsackInfoRet ret = new RoleKnapsackInfoRet();

        if (req != null)
        {
            //获取当前玩家数据
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null)
            {
                //获取当前角色背包数据
                RepeatedField<RoleKnapsackSlot> roleknapsackSlots = onlineRole.KnapsackInfo.RoleKnapsackSlotLst;
                //循环当前角色背包数据，进行比较或者合并
                for (int i = 0; i < roleknapsackSlots.Count; i++)
                {
                    RoleKnapsackSlot currSlot = roleknapsackSlots[i];
                    if (currSlot.Count > 0)
                    {
                        //要比较的对象
                        for (int j = i + 1; j < roleknapsackSlots.Count; j++)
                        {
                            RoleKnapsackSlot compareSlot = roleknapsackSlots[j];
                            if (compareSlot.Count > 0)
                            {
                                //获取当前被比较的对象各当前背包格子，判断
                                ItemInfo currItem = LubanMGR.Instance.GetItemInfoById(currSlot.ItemId);
                                ItemInfo compareItem = LubanMGR.Instance.GetItemInfoById(compareSlot.ItemId);
                                //判断是否是同一物品，并且是否可以叠加
                                if (currSlot.ItemId == compareSlot.ItemId && currItem.BCanBeStacked == 1)
                                {
                                    //可以叠加，进行合并
                                    currSlot.Count += compareSlot.Count;
                                    //清空被合并的格子
                                    compareSlot.Count = 0;
                                    compareSlot.ItemId = 0;
                                }
                                else
                                {
                                    //比较
                                    if (CompareItem(currItem, compareItem))
                                    {
                                        SwopItem(ref currSlot, ref compareSlot);
                                    }
                                }
                            }
                        }
                        //检查当前格子的前面一个是否为空，找出有序的给背包格子来存放物品
                        if (i > 0 && roleknapsackSlots[i - 1].Count == 0)
                        {
                            RoleKnapsackSlot emptySlot = GetEmptyKnapsackSlot(onlineRole.KnapsackInfo);
                            if (emptySlot != null)
                            {
                                //交换数据
                                SwopItem(ref currSlot, ref emptySlot);
                            }
                        }
                    }
                }
                ret = onlineRole.KnapsackInfo;
            }
            else
            {
                ret.CmdCode = CmdCode.RoleNoExist;
            }
        }
        else
        {
            ret.CmdCode = CmdCode.ReqParamError;
        }

        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        session.SendData(basePackage, NetDefine.CMD_RoleKnapsackClearUpCode, ret.ToByteString());
    }
    //判断要不要交换位置
    private bool CompareItem(ItemInfo currItem, ItemInfo compareItem)//武器前面，强化等级高的在前面
    {
        //判断物品类型
        if (currItem.Type < 10 && compareItem.Type >= 10)
        {
            return true;
        }
        if (currItem.Type >= 10 && compareItem.Type < 10)
        {
            return false;
        }

        //判断物品等级
        if (currItem.Grade < compareItem.Grade)
        {
            return true;
        }
        return false;
    }
    //穿戴装备处理逻辑
    internal void RolePutOnEquip(ServerBase serverBase, BasePackage basePackage, PutOnEquipReq req)
    {
        PutOnEquipRet ret = new PutOnEquipRet();
        if (req != null)
        {
            //获取当前操作的角色信息
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null)
            {
                //获取要装备的装备格子数据，以及拖拽过来的背包格子数据
                RoleWearEquipSlot wearEquipSlot = onlineRole.WearEquipInfo.RoleWearEquipLst[req.WearQuipSlotNo];
                RoleKnapsackSlot KnapsackSlot = onlineRole.KnapsackInfo.RoleKnapsackSlotLst[req.KnapsackSlotNo];

                //获取拖拽中背包格子的物品信息
                ItemInfo knapsackItem = LubanMGR.Instance.GetItemInfoById(KnapsackSlot.ItemId);
                if (knapsackItem != null && wearEquipSlot.Type == knapsackItem.Type)
                {
                    ItemInfo equipItem = LubanMGR.Instance.GetItemInfoById(wearEquipSlot.ItemId);
                    if (equipItem == null)//当前装备格子下没有穿装备
                    {
                        equipItem = new ItemInfo();
                        wearEquipSlot.ItemId = KnapsackSlot.ItemId;
                        KnapsackSlot.ItemId = 0;
                        KnapsackSlot.Count = 0;

                    }
                    else//有装备
                    {
                        int itemItemId = wearEquipSlot.ItemId;
                        wearEquipSlot.ItemId = KnapsackSlot.ItemId;
                        KnapsackSlot.ItemId = itemItemId;
                    }
                    LogMsg.Info("onlineRole1::" + onlineRole.MRinfo);
                    //更新当前角色的属性信息
                    UPdataRoleAttrInfo(onlineRole, knapsackItem, equipItem);
                    LogMsg.Info("onlineRole2::" + onlineRole.MRinfo);

                    ret.WearEquipSlot = wearEquipSlot;
                    ret.KnapsackSlot = KnapsackSlot;
                    ret.BaseInfo = onlineRole.MRinfo.BaseInfo;
                }
                else
                {
                    ret.CmdCode = CmdCode.ReqParamError;
                }
            }
            else
            {
                ret.CmdCode = CmdCode.RoleNoExist;
            }
        }
        else
        {
            ret.CmdCode = CmdCode.ReqParamError;
        }

        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        session.SendData(basePackage, NetDefine.CMD_RolePutOnEquipCode, ret.ToByteString());
    }
    //更新角色属性信息
    private void UPdataRoleAttrInfo(OnlineRole onlineRole, ItemInfo knapsackItem, ItemInfo equipItem)
    {
        onlineRole.MRinfo.BaseInfo.MapId += (knapsackItem.HP - equipItem.HP);
        onlineRole.MRinfo.BaseInfo.CurrHp += (knapsackItem.HP - equipItem.HP);

        onlineRole.MRinfo.BaseInfo.MaxMp += (knapsackItem.MP - equipItem.MP);
        onlineRole.MRinfo.BaseInfo.CurrMp += (knapsackItem.MP - equipItem.MP);

        onlineRole.MRinfo.BaseInfo.Akt += (knapsackItem.Atk - equipItem.Atk);
        onlineRole.MRinfo.BaseInfo.Def += (knapsackItem.Def - equipItem.Def);
        onlineRole.MRinfo.BaseInfo.Crit += (knapsackItem.Crit - equipItem.Crit);
        onlineRole.MRinfo.BaseInfo.Dodge += (knapsackItem.Dodeg - equipItem.Dodeg);
        onlineRole.MRinfo.BaseInfo.Hit += (knapsackItem.Hit - equipItem.Hit);
        onlineRole.MRinfo.BaseInfo.Penet += (knapsackItem.Penet - equipItem.Penet);
    }
    //卸下装备处理逻辑
    internal void RoleUnloadEquip(ServerBase serverBase, BasePackage basePackage, UnloadEquipReq req)
    {
        UnloadEquipRet ret = new UnloadEquipRet();
        if (req != null)
        {
            //获取当前操作的角色信息
            OnlineRole onlineRole = Game_Global.Instance.GetOnlineRoleById(req.RoleId);
            if (onlineRole != null)
            {
                //获取要装备的装备格子数据，以及拖拽过来的背包格子数据
                RoleWearEquipSlot wearEquipSlot = onlineRole.WearEquipInfo.RoleWearEquipLst[req.WearQuipSlotNo];
                RoleKnapsackSlot KnapsackSlot = onlineRole.KnapsackInfo.RoleKnapsackSlotLst[req.KnapsackSlotNo];

                if (KnapsackSlot.Count > 0)
                {
                    KnapsackSlot = GetEmptyKnapsackSlot(onlineRole.KnapsackInfo);
                }

                if (KnapsackSlot != null)
                {
                    ItemInfo equipItem = LubanMGR.Instance.GetItemInfoById(wearEquipSlot.ItemId);

                    KnapsackSlot.ItemId = wearEquipSlot.ItemId;
                    KnapsackSlot.Count = 1;

                    wearEquipSlot.ItemId = 0;

                    //更新当前角色的属性信息
                    UPdataRoleAttrInfo(onlineRole, new ItemInfo(), equipItem);

                    ret.WearEquipSlot = wearEquipSlot;
                    ret.KnapsackSlot = KnapsackSlot;
                    ret.BaseInfo = onlineRole.MRinfo.BaseInfo;
                }
                else
                {
                    ret.CmdCode = CmdCode.KnapsackFull;
                }


            }
            else
            {
                ret.CmdCode = CmdCode.RoleNoExist;
            }
        }
        else
        {
            ret.CmdCode = CmdCode.ReqParamError;
        }

        Session session = SessionMgr.Instance.GetSession(basePackage.GateSessionId);
        session.SendData(basePackage, NetDefine.CMD_RoleUnloadEquipCode, ret.ToByteString());
    }
}

