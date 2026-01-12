using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//当用户注册时候，存放注册信息的表

[SugarTable("account", TableDescription = "用户表")]

internal class AccountTable
{

    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]//数据库是自增才配自增 IsPrimaryKey表示是否是主键，IsIdentity表示是否自增长
    public int Id { get; set; }

    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    //状态
    public byte State { get; set; }//意味着以后删除数据时候，状态置为0，如果要回复，变成1就好了
    //用户名
    [SugarColumn(Length = 30)]
    public string UserName { get; set; }
    //手机号
    [SugarColumn(Length = 15)]
    public string PhoneNum { get; set; }

    //密码
    [SugarColumn(Length = 30)]
    public string Password { get; set; }


    //用户最后登录的服务器id
    public int LastLoginServerId { get; set; }


    //创建时间
    public DateTime CreateDate { get; set; }

    // 更新时间
    public DateTime UpdateDate { get; set; }
}

