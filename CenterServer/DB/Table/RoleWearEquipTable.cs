using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

[SugarTable("role_wear_euqip", tableDescription: "角色穿戴的装备")]
internal class RoleWearEquipTable
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]//数据库是自增才配自增 IsPrimaryKey表示是否是主键，IsIdentity表示是否自增长
    public int Id { get; set; } // 主键

    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    //状态
    public byte State { get; set; }

    //角色id
    public int RoleId { get; set; } // 角色ID
    //穿戴的装备信息，物品id，物品类型
    //1001,1|0,0|1022,2|0,0|0,0 代表5个位置的装备，第一位置穿戴物品id1001类型1，第二位置没有穿戴，第三位置穿戴物品id1022类型2，第四和第五位置没有穿戴
    public string wearEquip { get; set; } // 穿戴装备信息，格式：equipId,equipId,...代表每个位置穿戴的装备ID，没有穿戴则为0

    //创建时间
    public DateTime CreateDate { get; set; } // 创建时间

    // 更新时间
    public DateTime UpdateDate { get; set; } // 更新时间

    // 新增字段：服务器ID
    public int ServerId { get; set; } // 所属服务器ID
}

