using cfg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum AI_TYPE
{
    AI_IDLE,//待机
    AI_MOVE_RAND,//随机移动
    AI_MOVE_TARGET,//移动向目标
    AI_WALK,//行走
    AI_ATTACK,//攻击
}

internal class MonsterMGR
{
    //怪兽ai字典
    private Dictionary<int, MonsterThink> _monsterThinkDic;


    public void init()
    {
        _monsterThinkDic = new Dictionary<int, MonsterThink>();
        //创建所有怪兽
        CreateMonster();
    }

    private void CreateMonster()
    {
        //获取所有怪兽数据
        Dictionary<int, MonsterInfo> monsterInfoDic = LubanMGR.Instance.GetMonsterInfo();

        int id = 1;
        //循环所有的怪兽，创建
        foreach (var monsterInfo in monsterInfoDic.Values)
        {
            //当前怪兽是否激活
            if (monsterInfo.Active)
            {
                for (int i = 0; i < monsterInfo.Count; i++)
                {
                    //创建怪兽基础信息
                    RoleBaseInfo baseInfo = new RoleBaseInfo()
                    {
                        RoleId = id++, //唯一标识符
                        AccountId = monsterInfo.Id,
                        Nickname = monsterInfo.Name,
                        Level = monsterInfo.Level,
                        MaxHp = monsterInfo.HP,
                        CurrHp = monsterInfo.HP,
                        MaxMp = monsterInfo.MP,
                        CurrMp = monsterInfo.MP,
                        Akt = monsterInfo.Atk,
                        Def = monsterInfo.Def,
                        Crit = monsterInfo.Crit,
                        Dodge = monsterInfo.Dodge,
                        Hit = monsterInfo.Hit,
                        Penet = monsterInfo.Penet,
                        //Pos = "559.633118_18.6589432_2001.59521_0",
                        Pos = monsterInfo.BornPos,

                    };
                    //  Console.WriteLine($"=== 创建怪物 {baseInfo.Nickname} (ID: {baseInfo.RoleId}) 在测试位置: {baseInfo.Pos}");

                    MonsterThink monsterThink = new MonsterThink(baseInfo, monsterInfo.SkillList);
                    _monsterThinkDic[baseInfo.RoleId] = monsterThink;
                }
            }
        }
    }


    public void UPdate()
    {
        if (_monsterThinkDic.Count <= 0) { return; }

        foreach (var monsterThink in _monsterThinkDic.Values)
        {
            monsterThink.DoAI();
        }
    }
}

