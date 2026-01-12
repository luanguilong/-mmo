using cfg;
using Org.BouncyCastle.Tls;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//处理登录模块相关的数据库业务类
public class LoginModle
{
    SqlSugarClient _db;
    public LoginModle(SqlSugarClient db)
    {
        _db = db;
    }
    //创建角色请求处理
    internal CreateRoleRet CreateRole(CreateRoleReq req)
    {
        CreateRoleRet ret = new CreateRoleRet();

        // 查询当前服务器是否已存在相同昵称的角色
        RoleTable roleTable = _db.Queryable<RoleTable>()
            .Where(v => v.ServerId == req.GameServerId && v.NickName == req.Nickname)
            .First();
        if (roleTable != null)
        {
            // 昵称已经存在
            ret.CmdCode = CmdCode.NicknameExist;
        }
        else
        {
            // 创建新角色
            RoleTable role = new RoleTable()
            {
                AccountID = req.AccountId,
                Money = 10000, // 默认0，买东西测试
                NickName = req.Nickname,
                JobID = req.JobId,
                Level = 1,
                Exp = 0,
                SkillUpPoint = 6, // 技能升级点，默认1，用于测试
                MaxHP = 1000,
                CurHP = 1000,
                MaxMP = 2000,
                CurMP = 1000,
                Atk = 12,
                Def = 12,
                Crit = 12,
                Dodeg = 12,
                Hit = 12,
                Penet = 12,
                Pos = "",//角色默认位置
                CameraOffset = "",
                MapId = 1,
                ServerId = req.GameServerId,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
            };

            //插入角色数据，返回插入时的id作为角色id
            int id = _db.Insertable(role).ExecuteReturnIdentity();
            if (id > 0)
            {
                //为角色创建技能信息
                CreateRoleSkillInfo(id, role.JobID, role.ServerId);

                //为角色创建背包信息
                CreateRoleKnapsackInfo(id);

                //为角色创建穿戴装备信息
                CreateRoleWearEquipInfo(id);


                ret.RoleId = id;
                ret.Nickname = role.NickName;
                ret.JobId = role.JobID;
                ret.Level = role.Level;

            }
            else
            {
                ret.CmdCode = CmdCode.ServerError;
            }
        }
        return ret;
    }
    //为角色创建穿戴装备信息
    private void CreateRoleWearEquipInfo(int roleId)
    {
        //查询穿戴装备表先删后创
        RoleWearEquipTable roleWearEquipTable = _db.Queryable<RoleWearEquipTable>().Where(v => v.RoleId == roleId).First();
        if (roleWearEquipTable != null)
        {
            _db.Deleteable(roleWearEquipTable).ExecuteCommand();
        }
        roleWearEquipTable = new RoleWearEquipTable();
        roleWearEquipTable.RoleId = roleId;

        //创建角色默认的穿戴装备信息数据
        //创建装备格子数据
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 10; i++) //100个格子
        {
            if (i == 9)
            {
                sb.Append($"{0},{0}");
            }
            else
            {
                sb.Append($"{0},{0}|"); //物品id为0，数量为0表示空格子,并且加分割符代表下一个分割
            }
        }
        roleWearEquipTable.wearEquip = sb.ToString();
        _db.Insertable(roleWearEquipTable).ExecuteCommand();

    }

    //为角色创建背包信息
    private void CreateRoleKnapsackInfo(int roleId)
    {
        RoleKnapsackTable roleKnapsackTable = _db.Queryable<RoleKnapsackTable>().Where(v => v.RoleId == roleId).First();
        if (roleKnapsackTable != null)
        {
            _db.Deleteable(roleKnapsackTable).ExecuteCommand();
        }

        roleKnapsackTable = new RoleKnapsackTable();
        roleKnapsackTable.RoleId = roleId;
        //创建背包格子数据
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 100; i++) //100个格子
        {
            if (i == 99)
            {
                sb.Append($"{0},{0}");
            }
            else
            {
                sb.Append($"{0},{0}|"); //物品id为0，数量为0表示空格子,并且加分割符代表下一个分割
            }
        }

        roleKnapsackTable.knapsack = sb.ToString();
        _db.Insertable(roleKnapsackTable).ExecuteCommand();
    }

    //为角色创建技能信息
    private void CreateRoleSkillInfo(int roleId, int jobId, int serverId)
    {
        // +++ 1. 开始日志 +++
        Console.WriteLine($"[技能创建] >>> 开始。角色ID: {roleId}, 职业ID: {jobId}, 服务器ID: {serverId}");

        // 删除技能表数据（按角色和服务器）
        List<RoleSkillTable> roleSkillTables = _db.Queryable<RoleSkillTable>()
            .Where(v => v.RoleId == roleId && v.ServerId == serverId)
            .ToList();
        Console.WriteLine($"[技能创建] 清理旧数据：删除前查询到 {roleSkillTables?.Count ?? 0} 条旧记录。");
        if (roleSkillTables != null && roleSkillTables.Count > 0)
        {
            int deletedRows = _db.Deleteable(roleSkillTables).ExecuteCommand();
            Console.WriteLine($"[技能创建] 清理旧数据：成功删除 {deletedRows} 条记录。");
        }
        roleSkillTables = new List<RoleSkillTable>(); // 重新初始化列表

        // +++ 2. 获取技能配置 +++
        Dictionary<int, Skillinfo> skillInfoDic = LubanMGR.Instance.GetskillInfoByJob(jobId);
        Console.WriteLine($"[技能创建] 从Luban配置读取到 {skillInfoDic?.Count ?? 0} 个技能。");

        if (skillInfoDic == null || skillInfoDic.Count == 0)
        {
            Console.WriteLine($"[技能创建] 错误：未找到职业 {jobId} 的技能配置！流程终止。");
            return;
        }

        // +++ 3. 构建插入数据 +++
        Console.WriteLine($"[技能创建] 开始构建技能数据列表...");
        foreach (var item in skillInfoDic)
        {
            var roleSkillTable = new RoleSkillTable()
            {
                RoleId = roleId,
                SkillId = item.Value.Id,
                Level = 0,
                BindKey = "",
                ServerId = serverId,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                State = 1 // 确保状态字段有值
            };
            // 为角色添加普通攻击技能
            if (roleSkillTable.SkillId == 10010)
            {
                roleSkillTable.Level = 1;
                roleSkillTable.BindKey = "Q";
                Console.WriteLine($"[技能创建]   技能 {item.Value.Id} 设置为默认攻击 (等级1, 按键Q)");
            }
            roleSkillTables.Add(roleSkillTable);
        }
        Console.WriteLine($"[技能创建] 数据构建完成，共 {roleSkillTables.Count} 条待插入。");

        // +++ 4. 执行插入（核心诊断点）+++
        Console.WriteLine($"[技能创建] 正在执行数据库插入...");
        try
        {
            // 关键：获取并打印SQL（调试用）
            // var sql = _db.Insertable(roleSkillTables).ToSqlString();
            // Console.WriteLine($"[技能创建] 生成的SQL语句（第一条）: {sql}");

            int affectedRows = _db.Insertable(roleSkillTables).ExecuteCommand();
            Console.WriteLine($"[技能创建] 数据库插入完成。受影响行数: {affectedRows} (预期: {roleSkillTables.Count})");

            if (affectedRows != roleSkillTables.Count)
            {
                Console.WriteLine($"[技能创建] 警告：插入行数 ({affectedRows}) 与预期 ({roleSkillTables.Count}) 不符！");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[技能创建] 数据库插入异常: {ex.Message}");
            Console.WriteLine($"[技能创建] 异常堆栈: {ex.StackTrace}");
            return; // 发生异常，直接返回
        }

        // +++ 5. 插入后立即验证 +++
        Console.WriteLine($"[技能创建] 正在验证插入结果...");
        try
        {
            var verifyList = _db.Queryable<RoleSkillTable>()
                               .Where(v => v.RoleId == roleId && v.ServerId == serverId)
                               .ToList();
            Console.WriteLine($"[技能创建] 验证查询：数据库中角色 {roleId} 在服务器 {serverId} 的技能记录数: {verifyList.Count}");

            if (verifyList.Count > 0)
            {
                Console.WriteLine($"[技能创建] 验证成功！技能数据已入库。");
            }
            else
            {
                Console.WriteLine($"[技能创建] 严重错误：验证查询返回0条记录，数据未持久化！");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[技能创建] 验证查询时发生异常: {ex.Message}");
        }

        Console.WriteLine($"[技能创建] <<< 流程结束。\n");
    }
    //请求获取服务器列表处理
    internal GetServerListRet GetServerList(GetServerListReq req)
    {
        GetServerListRet ret = new GetServerListRet();

        if (req.ServerId == 0)
        {
            //查询服务器表
            List<GameServerTable> gameServerTables = _db.Queryable<GameServerTable>().ToList();
            if (gameServerTables != null && gameServerTables.Count > 0)
            {
                for (int i = 0; i < gameServerTables.Count; i++)
                {
                    GameServer gameServer = new GameServer()
                    {
                        ServerId = gameServerTables[i].Id,
                        ServerName = gameServerTables[i].ServerName,
                        RunState = gameServerTables[i].RunState,
                        IsNew = gameServerTables[i].IsNew,
                        IpHost = gameServerTables[i].IPHost,
                        Prot = gameServerTables[i].Port,
                    };
                    ret.GameServers.Add(gameServer);
                }
            }
            else
            {
                ret.CmdCode = CmdCode.ServerError;
            }
        }
        return ret;
    }


    //登录请求处理
    internal LoginRet Login(LoginReq req)
    {
        LoginRet ret = new LoginRet();

        AccountTable accountTable = _db.Queryable<AccountTable>().Where(v => v.UserName == req.UserName).First();
        if (accountTable == null)
        {
            ret.CmdCode = CmdCode.AccNotExist;//账号不存在
        }
        else
        {
            if (accountTable.Password.Equals(req.Password))
            {
                if (accountTable.State != 1)//账号禁用
                {
                    ret.CmdCode = CmdCode.AccDisable;
                }
                else
                {
                    //账号是否已经登录
                    //登录成功
                    GameServerTable gameServer = _db.Queryable<GameServerTable>().Where(v => v.Id == accountTable.LastLoginServerId).First();
                    if (gameServer != null)
                    {
                        ret.GameServers = new GameServer()
                        {
                            ServerId = gameServer.Id,
                            ServerName = gameServer.ServerName,
                            RunState = gameServer.RunState,
                            IsNew = gameServer.IsNew,
                            IpHost = gameServer.IPHost,
                            Prot = gameServer.Port,
                        };
                    }

                    ret.AccountId = accountTable.Id;
                }

            }
            else
            {//密码错误
                ret.CmdCode = CmdCode.PasswordError;
            }
        }


        return ret;
    }

    //请求登录游戏服务器处理
    internal LoginGameServerRet LoginGameServer(LoginGameServerReq req)
    {
        LoginGameServerRet ret = new LoginGameServerRet();

        AccountTable accountTable = _db.Queryable<AccountTable>().Where(v => v.Id == req.AccountId).First();
        if (accountTable != null)
        {
            GameServerTable gameServerTable = _db.Queryable<GameServerTable>().Where(v => v.Id == req.GameServerId).First();
            if (gameServerTable != null)
            {
                accountTable.LastLoginServerId = req.GameServerId;
                if (_db.Updateable(accountTable).ExecuteCommand() > 0)
                {
                    // 查询角色表，增加 ServerId 条件
                    RoleTable roleTable = _db.Queryable<RoleTable>()
                        .Where(v => v.AccountID == req.AccountId && v.ServerId == req.GameServerId)
                        .First();
                    if (roleTable != null)
                    {
                        ret.CreateRoleInfo = new CreateRoleRet()
                        {
                            RoleId = roleTable.Id,
                            Nickname = roleTable.NickName,
                            JobId = roleTable.JobID,
                            Level = roleTable.Level,
                        };
                    }
                }
                else
                {
                    ret.CmdCode = CmdCode.ReqParamError; // 服务端发送错误
                }
            }
            else
            {
                ret.CmdCode = CmdCode.ReqParamError; // 请求参数错误
            }
        }
        else
        {
            ret.CmdCode = CmdCode.AccNotExist; // 用户不存在
        }

        return ret;
    }


    //注册账号
    internal RegistRet RegistAccount(RegistReg req)
    {
        RegistRet ret = new RegistRet();
        //判断是否已经注册
        List<AccountTable> accountTables = _db.Queryable<AccountTable>().Where(V => V.UserName == req.UserName).ToList();
        if (accountTables.Count > 0)
        {
            ret.CmdCode = CmdCode.AcctExist;//账号已经存在
        }
        else
        {
            //注册
            AccountTable accountTable = new AccountTable()
            {
                UserName = req.UserName,
                PhoneNum = req.PhoneNum,
                Password = req.Password,
                LastLoginServerId = 1,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
            };

            //插入数据
            int id = _db.Insertable(accountTable).ExecuteCommand();
            if (id <= 0) //说明注册失败
            {
                ret.CmdCode = CmdCode.ServerError;//暂时
            }
        }
        return ret;
    }

    //开始游戏请求处理
    internal StartGameRet StartGame(StartGameReq req)
    {
        StartGameRet ret = new StartGameRet();

        RoleTable role = _db.Queryable<RoleTable>().Where(v => v.Id == req.RoleId).First();
        if (role != null)
        {
            //角色基础信息
            RoleBaseInfo baseInfo = new RoleBaseInfo()
            {
                RoleId = role.Id,
                Nickname = role.NickName,
                Level = role.Level,
                MaxHp = role.MaxHP,
                CurrHp = role.CurHP,
                MaxMp = role.MaxMP,
                CurrMp = role.CurMP,
                Akt = role.Atk,
                Def = role.Def,
                Crit = role.Crit,
                Dodge = role.Dodeg,
                Hit = role.Hit,
                Penet = role.Penet,
                Pos = role.Pos,
                MapId = role.MapId,
                JobId = role.JobID,
            };
            //主角信息
            MainRoleInfo mainRoleInfo = new MainRoleInfo()
            {
                BaseInfo = baseInfo,
                AccountId = role.AccountID,
                Money = role.Money,

                Exp = role.Exp,
                SkillUpPoint = role.SkillUpPoint,
                CameraOffset = role.CameraOffset,
                ServerId = role.ServerId,
            };


            ret.MainRoleInfo = mainRoleInfo;
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNoExist;//角色不存在
        }

        return ret;
    }
    //更新角色信息
    internal void UpdateRoleInfo(MainRoleInfo mainRoleInfo)
    {
        RoleTable role = _db.Queryable<RoleTable>().Where(v => v.Id == mainRoleInfo.BaseInfo.RoleId).First();
        if (role != null)
        {
            role.Money = mainRoleInfo.Money;
            role.NickName = mainRoleInfo.BaseInfo.Nickname;
            role.Level = mainRoleInfo.BaseInfo.Level;
            role.Exp = mainRoleInfo.Exp;
            role.SkillUpPoint = mainRoleInfo.SkillUpPoint;

            //属性更新
            role.MaxHP = mainRoleInfo.BaseInfo.MaxHp;
            role.CurHP = mainRoleInfo.BaseInfo.CurrHp;
            role.MaxMP = mainRoleInfo.BaseInfo.MaxMp;
            role.CurMP = mainRoleInfo.BaseInfo.CurrMp;
            role.Atk = mainRoleInfo.BaseInfo.Akt;
            role.Def = mainRoleInfo.BaseInfo.Def;
            role.Crit = mainRoleInfo.BaseInfo.Crit;
            role.Dodeg = mainRoleInfo.BaseInfo.Dodge;
            role.Hit = mainRoleInfo.BaseInfo.Hit;
            role.Penet = mainRoleInfo.BaseInfo.Penet;

            //位置，地图，相机，服务器更新
            role.Pos = mainRoleInfo.BaseInfo.Pos;
            role.MapId = mainRoleInfo.BaseInfo.MapId;
            role.CameraOffset = mainRoleInfo.CameraOffset;
            role.ServerId = mainRoleInfo.ServerId;

            role.UpdateDate = DateTime.Now;

            _db.Updateable(role).ExecuteCommand();

        }
    }
    //更新角色技能信息
    internal void UpdateRoleSkillInfo(RoleSkillInfoRet skillInfo)
    {

    }
    //更新角色背包信息
    internal void UpdateRoleKnapsackInfo(RoleKnapsackInfoRet knapsackInfo)
    {
        RoleKnapsackTable knapsackTable = _db.Queryable<RoleKnapsackTable>().Where(v => v.RoleId == knapsackInfo.RoleId).First();
        if (knapsackTable != null)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < knapsackInfo.RoleKnapsackSlotLst.Count; i++)
            {
                if (i == knapsackInfo.RoleKnapsackSlotLst.Count - 1)
                {
                    sb.Append($"{knapsackInfo.RoleKnapsackSlotLst[i].ItemId},{knapsackInfo.RoleKnapsackSlotLst[i].Count}");
                }
                else
                {
                    sb.Append($"{knapsackInfo.RoleKnapsackSlotLst[i].ItemId},{knapsackInfo.RoleKnapsackSlotLst[i].Count}|");
                }

            }
            knapsackTable.knapsack = sb.ToString();
            knapsackTable.UpdateDate = DateTime.Now;

            _db.Updateable(knapsackTable).UpdateColumns("knapsack", "UpdateDate").ExecuteCommand();//只更新修改的列
        }
    }
    //更新角色穿戴装备信息
    internal void UpdateRoleWearEquipInfo(RoleWearEquipInfoRet wearEquipInfo)
    {
        RoleWearEquipTable wearEquipTable = _db.Queryable<RoleWearEquipTable>().Where(v => v.RoleId == wearEquipInfo.RoleId).First();
        if (wearEquipTable != null)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < wearEquipInfo.RoleWearEquipLst.Count; i++)
            {
                if (i == wearEquipInfo.RoleWearEquipLst.Count - 1)
                {
                    sb.Append($"{wearEquipInfo.RoleWearEquipLst[i].ItemId},{wearEquipInfo.RoleWearEquipLst[i].Type}");
                }
                else
                {
                    sb.Append($"{wearEquipInfo.RoleWearEquipLst[i].ItemId},{wearEquipInfo.RoleWearEquipLst[i].Type}|");
                }

            }
            wearEquipTable.wearEquip = sb.ToString();
            wearEquipTable.UpdateDate = DateTime.Now;

            _db.Updateable(wearEquipTable).UpdateColumns("wearEquip", "UpdateDate").ExecuteCommand();//只更新修改的列
        }
    }
}
