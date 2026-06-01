using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
internal class Center_RoleModel
{
    SqlSugarClient _db;
    public Center_RoleModel(SqlSugarClient db)
    {
        _db = db;

        // 开启详细的SQL日志
        _db.Aop.OnLogExecuting = (sql, pars) =>
        {
            string fullSql = sql;
            if (pars != null && pars.Length > 0)
            {
                foreach (var param in pars)
                {
                    object value = param.Value;
                    if (value == null) value = "NULL";
                    if (value is string || value is DateTime)
                        value = $"'{value}'";

                    fullSql = fullSql.Replace(param.ParameterName, value.ToString());
                }
            }

            Console.WriteLine($"[SQL执行] {DateTime.Now:HH:mm:ss.fff} - {fullSql}");
        };
    }

    // 在Center_RoleModel类中添加技能到按键的映射
    private static Dictionary<int, string> _skillKeyMapping = new Dictionary<int, string>()
{
    {10010, "Q"},  // 普通攻击
    {10040, "E"},  // 清风剑法
    {10050, "R"},  // 千影剑决
    {10060, "1"},  // 斩天剑
    {10070, "2"},  // 无限剑决
};

    /// <summary>
    /// 升级角色技能
    /// </summary>
    internal UpgradeSkillRet UpgradeRoleSkill(UpgradeSkillReq req)
    {
        UpgradeSkillRet ret = new UpgradeSkillRet
        {
            RoleId = req.RoleId,
            SkillId = req.SkillId,
            CmdCode = CmdCode.Succe
        };

        Console.WriteLine($"[Center_RoleModel] 开始升级技能: 角色{req.RoleId} 技能{req.SkillId}");
        Console.WriteLine($"[Center_RoleModel] 当前时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");

        try
        {
            // 1. 开启事务
            Console.WriteLine($"[Center_RoleModel] 开启事务...");
            _db.Ado.BeginTran();
            Console.WriteLine($"[Center_RoleModel] 事务已开启");

            // 2. 获取角色信息
            Console.WriteLine($"[Center_RoleModel] 查询角色信息: RoleId={req.RoleId}");
            RoleTable role = _db.Queryable<RoleTable>()
                .Where(v => v.Id == req.RoleId && v.State == 1)
                .First();

            if (role == null)
            {
                ret.CmdCode = CmdCode.RoleNoExist;
                Console.WriteLine($"[Center_RoleModel] 错误: 角色{req.RoleId}不存在或状态异常");
                return ret;
            }

            Console.WriteLine($"[Center_RoleModel] 找到角色: 主键ID={role.Id}, 技能点={role.SkillUpPoint}, 服务器ID={role.ServerId}");

            // 3. 获取当前技能信息
            Console.WriteLine($"[Center_RoleModel] 查询当前技能: RoleId={req.RoleId}, SkillId={req.SkillId}");
            RoleSkillTable roleSkill = _db.Queryable<RoleSkillTable>()
                .Where(v => v.RoleId == req.RoleId && v.SkillId == req.SkillId && v.State == 1)
                .First();

            int currentLevel = roleSkill?.Level ?? 0;
            Console.WriteLine($"[Center_RoleModel] 当前技能等级: {currentLevel}");

            // 4. 验证升级条件
            if (role.SkillUpPoint < 1)
            {
                ret.CmdCode = CmdCode.SkillPointNotEnough;
                Console.WriteLine($"[Center_RoleModel] 错误: 技能点不足，当前{role.SkillUpPoint}，需要1");
                _db.Ado.RollbackTran();
                Console.WriteLine($"[Center_RoleModel] 事务已回滚（技能点不足）");
                return ret;
            }

            if (currentLevel >= 10)
            {
                ret.CmdCode = CmdCode.SkillMaxLevel;
                Console.WriteLine($"[Center_RoleModel] 错误: 技能已达最大等级10");
                _db.Ado.RollbackTran();
                Console.WriteLine($"[Center_RoleModel] 事务已回滚（已达最大等级）");
                return ret;
            }

            // 5. 执行升级
            // 5.1 扣除技能点
            int oldSkillPoints = role.SkillUpPoint;
            role.SkillUpPoint -= 1;
            role.UpdateDate = DateTime.Now;

            Console.WriteLine($"[Center_RoleModel] 更新角色技能点: ID={role.Id}, 新技能点={role.SkillUpPoint}");
            int updateRoleCount = _db.Updateable(role)
                .UpdateColumns(r => new { r.SkillUpPoint, r.UpdateDate })
                .Where(r => r.Id == role.Id)
                .ExecuteCommand();

            Console.WriteLine($"[Center_RoleModel] 更新角色影响行数: {updateRoleCount}");

            if (updateRoleCount <= 0)
            {
                Console.WriteLine($"[Center_RoleModel] 错误: 更新角色技能点失败");
                throw new Exception("更新角色技能点失败");
            }

            Console.WriteLine($"[Center_RoleModel] 扣除技能点成功: 从{oldSkillPoints}到{role.SkillUpPoint}");

            // 5.2 更新或插入技能记录
            int newLevel = currentLevel + 1;

            // 获取对应的按键
            string bindKey = "";
            if (_skillKeyMapping.TryGetValue(req.SkillId, out string key))
            {
                bindKey = key;
            }


            // 统一更新所有需要的字段
            if (roleSkill == null)
            {
                // 学习新技能
                roleSkill = new RoleSkillTable
                {
                    State = 1,
                    RoleId = req.RoleId,
                    SkillId = req.SkillId,
                    Level = 1,
                    BindKey = bindKey,  // 设置绑定按键
                    ServerId = role.ServerId,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now
                };

                int insertCount = _db.Insertable(roleSkill).ExecuteCommand();
                if (insertCount <= 0)
                {
                    Console.WriteLine($"[Center_RoleModel] 错误: 插入技能记录失败，影响行数={insertCount}");
                    throw new Exception("插入技能记录失败");
                }

                Console.WriteLine($"[Center_RoleModel] 插入新技能记录: 角色{req.RoleId} 技能{req.SkillId} 等级1 绑定按键={bindKey}");
            }
            else
            {
                // 升级已有技能
                int oldLevel = roleSkill.Level;

                // 如果是从0级升到1级，设置绑定按键
                if (oldLevel == 0 && newLevel == 1 && string.IsNullOrEmpty(roleSkill.BindKey))
                {
                    roleSkill.BindKey = bindKey;
                    Console.WriteLine($"[Center_RoleModel] 设置绑定按键: {bindKey}");
                }

                roleSkill.Level = newLevel;
                roleSkill.UpdateDate = DateTime.Now;

                // 更新数据库，总是更新Level、UpdateDate，必要时更新BindKey
                int updateCount = _db.Updateable(roleSkill)
                    .UpdateColumns(rs => new { rs.Level, rs.BindKey, rs.UpdateDate })
                    .Where(rs => rs.Id == roleSkill.Id)
                    .ExecuteCommand();

                if (updateCount <= 0)
                {
                    Console.WriteLine($"[Center_RoleModel] 错误: 更新技能记录失败，影响行数={updateCount}");
                    throw new Exception("更新技能记录失败");
                }

                Console.WriteLine($"[Center_RoleModel] 更新技能记录: 角色{req.RoleId} 技能{req.SkillId} 从{oldLevel}到{newLevel} 绑定按键={roleSkill.BindKey}");
            }

            // 6. 构造响应
            ret.NewLevel = newLevel;
            ret.SkillUpPoint = role.SkillUpPoint;

            // 7. 提交事务
            Console.WriteLine($"[Center_RoleModel] 提交事务...");
            _db.Ado.CommitTran();
            Console.WriteLine($"[Center_RoleModel] 事务已提交");

            Console.WriteLine($"[Center_RoleModel] 技能升级成功: 角色{req.RoleId} 技能{req.SkillId} 等级{newLevel} 剩余技能点{role.SkillUpPoint}");

            // 8. 立即验证数据库更新
            VerifyDatabaseUpdate(req.RoleId, req.SkillId, newLevel, role.SkillUpPoint);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Center_RoleModel] 异常: {ex.Message}");
            Console.WriteLine($"[Center_RoleModel] 回滚事务...");
            _db.Ado.RollbackTran();
            Console.WriteLine($"[Center_RoleModel] 事务已回滚");

            ret.CmdCode = CmdCode.ServerError;
            Console.WriteLine($"[Center_RoleModel] 异常堆栈: {ex.StackTrace}");
        }

        return ret;
    }

    /// <summary>
    /// 验证数据库更新
    /// </summary>
    private void VerifyDatabaseUpdate(int roleId, int skillId, int expectedLevel, int expectedSkillPoints)
    {
        try
        {
            Console.WriteLine($"[验证] 开始验证数据库更新...");
            Console.WriteLine($"[验证] 等待1秒让事务完全提交...");
            Thread.Sleep(1000); // 等待事务完全提交

            // 使用新的查询，避免缓存
            using (var verifyDb = new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = _db.CurrentConnectionConfig.ConnectionString,
                DbType = DbType.MySql,
                IsAutoCloseConnection = true
            }))
            {
                // 验证角色技能点
                var role = verifyDb.Queryable<RoleTable>()
                    .Where(v => v.Id == roleId)
                    .First();

                if (role != null)
                {
                    bool skillPointsMatch = role.SkillUpPoint == expectedSkillPoints;
                    Console.WriteLine($"[验证] 角色技能点: 数据库={role.SkillUpPoint}, 期望={expectedSkillPoints}, 匹配={skillPointsMatch}");

                    if (!skillPointsMatch)
                    {
                        Console.WriteLine($"[验证] 警告: 角色技能点不匹配!");
                    }
                }
                else
                {
                    Console.WriteLine($"[验证] 错误: 找不到角色{roleId}");
                }

                // 验证技能等级
                var skill = verifyDb.Queryable<RoleSkillTable>()
                    .Where(v => v.RoleId == roleId && v.SkillId == skillId)
                    .First();

                if (skill != null)
                {
                    bool levelMatch = skill.Level == expectedLevel;
                    Console.WriteLine($"[验证] 技能等级: 数据库={skill.Level}, 期望={expectedLevel}, 匹配={levelMatch}");

                    if (!levelMatch)
                    {
                        Console.WriteLine($"[验证] 警告: 技能等级不匹配!");
                    }
                }
                else
                {
                    Console.WriteLine($"[验证] 警告: 找不到技能记录，可能为新学习技能");
                }
            }

            Console.WriteLine($"[验证] 验证完成");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[验证] 验证异常: {ex.Message}");
        }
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

