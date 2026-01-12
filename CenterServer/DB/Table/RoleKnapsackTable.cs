using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

[SugarTable("role_knapsack", tableDescription: "角色背包表")]
internal class RoleKnapsackTable
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]//数据库是自增才配自增 IsPrimaryKey表示是否是主键，IsIdentity表示是否自增长
    public int Id { get; set; } // 主键

    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    //状态
    public byte State { get; set; }

    //角色id
    public int RoleId { get; set; }
    //背包格式 itemId，count（1001,2|1022,5）代表两个物品，物品id1001数量2，物品id1022数量5。|代表分割
    //比如一行四排，每个格子放一个物品，就是（1001，1|1002，1|1003，1|0，0）代表第一格放物品id1001数量1，第二格放物品id1002数量1，第三格放物品id1003数量1，第四格空着
    [SugarColumn(Length = 1200)]

    public string knapsack { get; set; }

    //创建时间
    public DateTime CreateDate { get; set; } // 创建时间

    // 更新时间
    public DateTime UpdateDate { get; set; } // 更新时间
}

