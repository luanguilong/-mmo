using Google.Protobuf.Collections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;


public class Global : MonoBehaviour
{
    public static Global Instance;

    private ResourcePackage package;

    // 登录信息
    public LoginRet LoginInfo { get; set; }

    // 主角信息
    public MainRoleInfo MRinfo { get; set; }

    /// <summary>等待复活期间为 true，期间血量显示为 0，避免被其它协议刷满。</summary>
    public bool IsAwaitingRevive { get; set; }
    // 主角控制器
    public RoleCtrlBase MRCtrl;

    // 所有技能信息缓存
    public Dictionary<int, RoleSkillInfo> AllSkills = new Dictionary<int, RoleSkillInfo>();

    /// <summary>
    /// 更新技能数据（收到 RoleSkillInfoRet 时调用）
    /// </summary>
    public void UpdateSkills(RepeatedField<RoleSkillInfo> skillList)
    {
        AllSkills.Clear();
        foreach (var skill in skillList)
        {
            AllSkills[skill.SkillId] = skill;
        }
    }

    /// <summary>
    /// 获取技能等级
    /// </summary>
    public int GetSkillLevel(int skillId)
    {
        if (AllSkills.TryGetValue(skillId, out var skill))
        {
            return skill.Level;
        }
        return 0; // 0 表示未学习
    }

    /// <summary>
    /// 检查技能是否已解锁（等级 > 0）
    /// </summary>
    public bool IsSkillUnlocked(int skillId)
    {
        return GetSkillLevel(skillId) > 0;
    }

    public ResourcePackage YooPackage
    {
        get => package;
    }
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(this);
        package = YooAssets.GetPackage("DefaultPackage");

        NetSocketMgr.Instance.Init();
        LubanMGR.Instance.Init();
    }

    private void OnApplicationQuit()
    {
        NetSocketMgr.Instance.Disconnect();
    }
}
