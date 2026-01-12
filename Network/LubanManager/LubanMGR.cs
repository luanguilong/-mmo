using cfg;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//数据包管理类
public class LubanMGR : Singleton<LubanMGR>
{
    private Dictionary<int, Skillinfo> _skillInfoDic;
    private Dictionary<int, NpcInfo> _NpcInfoDic;
    private Dictionary<int, ItemInfo> _itemInfoDic;
    public void Init()
    {
        Tables tables = new Tables((string file) => new Luban.ByteBuf(File.ReadAllBytes(
            $"F:/unity/GM_Servers/Network/LubanManager/TB/{file}.bytes")));//读取tb下所有带这个后缀的

        _skillInfoDic = tables.TbSkillinfo.DataMap;
        _NpcInfoDic = tables.TbNpcInfo.DataMap;
        _itemInfoDic = tables.TbItemInfo.DataMap;
    }

    #region 技能相关方法
    //获取技能相关数据
    public Dictionary<int, Skillinfo> GetSkillInfos()
    {
        return _skillInfoDic;
    }

    //根据技能id返回数据
    public Skillinfo GetSkillinfo(int skillId)
    {
        if (_skillInfoDic.ContainsKey(skillId))
        {
            return _skillInfoDic[skillId];
        }
        return null;
    }
    //根据职业获取技能
    public Dictionary<int, Skillinfo> GetskillInfoByJob(int jobId)
    {
        Dictionary<int, Skillinfo> _jobSkillInfos = new Dictionary<int, Skillinfo>();
        foreach (var item in _skillInfoDic)
        {
            if (item.Value.JobId == jobId)
            {
                _jobSkillInfos.Add(item.Key, item.Value);
            }
        }
        return _jobSkillInfos;
    }

    #endregion
    #region NPC相关方法

    public Dictionary<int, NpcInfo> GetNpcInfos()
    {
        return _NpcInfoDic;
    }

    public NpcInfo GetNpcInfoById(int npcId)
    {
        if (_NpcInfoDic.ContainsKey(npcId))
        {
            return _NpcInfoDic[npcId];
        }
        return null;
    }
    #endregion

    #region 获取物品相关方法

    public Dictionary<int, ItemInfo> GetItemInfos()
    {
        return _itemInfoDic;
    }

    public ItemInfo GetItemInfoById(int itemId)
    {
        if (_itemInfoDic.ContainsKey(itemId))
        {
            return _itemInfoDic[itemId];
        }
        return null;
    }
    #endregion
}

