using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//角色技能 数据库表，用于存储技能已经学会的技能
[SugarTable("role_skill", tableDescription: "角色技能表")]
internal class RoleSkillTable
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]//数据库是自增才配自增 IsPrimaryKey表示是否是主键，IsIdentity表示是否自增长
    public int Id { get; set; } // 主键

    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    //状态
    public byte State { get; set; }

    //角色id
    public int RoleId { get; set; } // 角色ID

    //技能id
    public int SkillId { get; set; } // 技能ID

    //技能等级
    public int Level { get; set; } // 技能等级

    //绑定的键盘按键
    public string BindKey { get; set; } // 绑定按键

    //创建时间
    public DateTime CreateDate { get; set; } // 创建时间

    // 更新时间
    public DateTime UpdateDate { get; set; } // 更新时间

    // 新增字段：服务器ID
    public int ServerId { get; set; } // 所属服务器ID
}

