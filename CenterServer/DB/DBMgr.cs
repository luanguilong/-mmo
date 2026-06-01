using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class DBMgr : Singleton<DBMgr>
{
    public SqlSugarClient InitDB()
    {
        ConnectionConfig connectionConfig = new ConnectionConfig()
        {
            // 本地运行前请修改为你的 MySQL 连接信息
            ConnectionString = "Server=localhost;Port=3306;DataBase=gm_game;User=root;Password=YOUR_PASSWORD;",
            DbType = DbType.MySql,
            IsAutoCloseConnection = true,
        };

        SqlSugarClient db = new SqlSugarClient(connectionConfig);

        //建库
        db.DbMaintenance.CreateDatabase();//达梦和Oracle不支持建库


        //建表（看文档迁移）
        db.CodeFirst.InitTables(typeof(AccountTable), typeof(GameServerTable), typeof(RoleTable),
            typeof(RoleSkillTable), typeof(RoleKnapsackTable), typeof(RoleWearEquipTable)); //所有库都支持  

        //for (int i = 0; i < 30; i++)
        //{
        //    GameServerTable gameServerTable = new GameServerTable()
        //    {
        //        ServerName = (i + 1) + "区 起源",
        //        RunState = 1,
        //        IsNew = 1,
        //        IPHost = NetDefine.IPHost,
        //        Port = NetDefine.GameServerPort,
        //        CreateDate = DateTime.Now,
        //        UpdateDate = DateTime.Now,
        //    };
        //    db.Insertable(gameServerTable).ExecuteCommand();
        //}

        return db;
    }
}
