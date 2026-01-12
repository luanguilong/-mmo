using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Center_RoleModel
{
    SqlSugarClient _db;
    public Center_RoleModel(SqlSugarClient db)
    {
        _db = db;
    }
    //获取角色穿戴装备信息
    internal RoleWearEquipInfoRet RoleWearEquipInfo(EnterWorldReq req)
    {
        RoleWearEquipInfoRet ret = new RoleWearEquipInfoRet();
        //获取角色穿戴装备表里的数据
        RoleWearEquipTable roleWearEquipTable = _db.Queryable<RoleWearEquipTable>().Where(v => v.RoleId == req.RoleId).First();
        if (roleWearEquipTable != null)
        {
            ret.RoleId = req.RoleId;
            //用|分割装备字符串
            string[] slotArr = roleWearEquipTable.wearEquip.Split('|');
            for (int i = 0; i < slotArr.Length; i++)
            {
                string[] dataArr = slotArr[i].Split(',');
                //每个装备格子数据
                RoleWearEquipSlot slot = new RoleWearEquipSlot()
                {
                    SlotNo = i,
                    ItemId = int.Parse(dataArr[0]),
                    Type = int.Parse(dataArr[1]),

                };
                ret.RoleWearEquipLst.Add(slot);
            }
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNoExist;
        }
        return ret;
    }

    //获取角色背包信息
    internal RoleKnapsackInfoRet RoleKnapsackInfo(EnterWorldReq req)
    {
        RoleKnapsackInfoRet ret = new RoleKnapsackInfoRet();

        RoleKnapsackTable roleKnapsackTable = _db.Queryable<RoleKnapsackTable>().Where(v => v.RoleId == req.RoleId).First();
        if (roleKnapsackTable != null)
        {
            ret.RoleId = req.RoleId;
            //用|分割背包字符串
            string[] slotArr = roleKnapsackTable.knapsack.Split('|');
            for (int i = 0; i < slotArr.Length; i++)
            {
                string[] dataArr = slotArr[i].Split(',');
                //每个背包格子数据
                RoleKnapsackSlot slot = new RoleKnapsackSlot()
                {
                    SlotNo = i,
                    ItemId = int.Parse(dataArr[0]),
                    Count = int.Parse(dataArr[1]),

                };
                ret.RoleKnapsackSlotLst.Add(slot);
            }
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNoExist;
        }
        return ret;
    }

    //获取角色技能信息
    internal RoleSkillInfoRet RoleSkillInfo(EnterWorldReq req)
    {
        RoleSkillInfoRet ret = new RoleSkillInfoRet();

        // +++ 关键诊断日志 +++
        Console.WriteLine($"[RoleSkillInfo] 收到请求 -> 角色ID: {req.RoleId}, 服务器ID: {req.ServerId}");
        // +++ 日志结束 +++

        // 查询角色的技能信息，增加 ServerId 条件
        List<RoleSkillTable> roleSkillTables = _db.Queryable<RoleSkillTable>()
            .Where(v => v.RoleId == req.RoleId && v.ServerId == req.ServerId)
            .ToList();

        // +++ 关键诊断日志 +++
        Console.WriteLine($"[RoleSkillInfo] 数据库查询结果 -> 记录数: {roleSkillTables?.Count ?? 0}");
        // +++ 日志结束 +++

        if (roleSkillTables != null && roleSkillTables.Count > 0)
        {
            ret.RoleId = req.RoleId;
            for (int i = 0; i < roleSkillTables.Count; i++)
            {
                RoleSkillInfo roleSkillInfo = new RoleSkillInfo()
                {
                    SkillId = roleSkillTables[i].SkillId,
                    Level = roleSkillTables[i].Level,
                    BindKey = roleSkillTables[i].BindKey,
                };
                ret.RoleSkillInfoLst.Add(roleSkillInfo);
            }
            // +++ 可选：成功日志 +++
            Console.WriteLine($"[RoleSkillInfo] 成功返回 {ret.RoleSkillInfoLst.Count} 个技能。");
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNoExist;
            // +++ 关键诊断日志 +++
            Console.WriteLine($"[RoleSkillInfo] 未找到技能，即将返回 RoleNoExist。");
            // 可以尝试打印一条原始SQL来验证查询条件（调试用）
            // var sql = _db.Queryable<RoleSkillTable>().Where(v => v.RoleId == req.RoleId && v.ServerId == req.ServerId).ToSql();
            // Console.WriteLine($"[RoleSkillInfo] 生成SQL: {sql}");
        }
        return ret;
    }


}

