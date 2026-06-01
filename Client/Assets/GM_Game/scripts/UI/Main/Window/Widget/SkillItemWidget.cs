using cfg;
using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillItemWidget : MonoBehaviour
{
    [SerializeField, Header("技能图标")] private Image _imgIcon;
    [SerializeField, Header("技能mask")] private Image _imgMask;

    [SerializeField, Header("技能名称")] private TMP_Text _texSkillName;
    [SerializeField, Header("技能等级")] private TMP_Text _texSkillLevel;
    [SerializeField, Header("技能简介")] private TMP_Text _texSkillDesc;

    [SerializeField] private Button _btnUpgrade; // 添加升级按钮
    [SerializeField] private TMP_Text _texUpgradeCost; // 升级消耗文本

    private int _skillId;
    private Skillinfo _skillConfig;
    private RoleSkillInfo _currentSkillInfo;

    // 添加公共方法获取技能ID
    public int GetSkillId() => _skillId;

    public void RefreshUI(RoleSkillInfo roleSkillInfo)
    {
        _skillId = roleSkillInfo.SkillId;//
        _currentSkillInfo = roleSkillInfo;//

        Debug.Log($"SkillItemWidget刷新UI: 技能ID={_skillId}, 等级={roleSkillInfo.Level}");


        if (roleSkillInfo != null)
        {
            if (roleSkillInfo.Level > 0)
            {
                _imgMask.gameObject.Show(false);
            }

            _texSkillLevel.SetText($"技能等级：{roleSkillInfo.Level}");

            Skillinfo skillinfo = LubanMGR.Instance.GetSkillinfo(roleSkillInfo.SkillId);
            if (skillinfo != null)
            {
                //设置技能图标
                ResourceManager.Instance.LoadSpriteAsync(skillinfo.Icon, (Sprite sprite) =>
                {
                    if (sprite == null) { return; }
                    _imgIcon.sprite = sprite;
                });

                _texSkillName.SetText(skillinfo.Name);
                _texSkillDesc.SetText(skillinfo.Desc);

                // 设置升级按钮
                SetupUpgradeButton(roleSkillInfo.Level);
            }
        }
    }


    private void SetupUpgradeButton(int currentLevel)
    {
        if (_btnUpgrade == null) return;

        // 获取当前技能点
        int skillPoints = Global.Instance.MRinfo?.SkillUpPoint ?? 0;

        // 判断是否可以升级
        bool isMaxLevel = currentLevel >= 10; // 假设最大10级
        bool canAfford = skillPoints > 0;
        bool canUpgrade = !isMaxLevel && canAfford;

        _btnUpgrade.interactable = canUpgrade;
        _btnUpgrade.gameObject.SetActive(!isMaxLevel);

        if (canUpgrade)
        {
            _texUpgradeCost.text = $"升级\n({skillPoints}点)";
            _texUpgradeCost.color = Color.white;
        }
        else if (isMaxLevel)
        {
            _texUpgradeCost.text = "已满级";
            _texUpgradeCost.color = Color.yellow;
        }
        else
        {
            _texUpgradeCost.text = "技能点不足";
            _texUpgradeCost.color = Color.red;
        }

        _btnUpgrade.onClick.RemoveAllListeners();
        _btnUpgrade.onClick.AddListener(OnUpgradeClick);
    }
    private void OnUpgradeClick()
    {
        Debug.Log("=== 开始技能升级流程 ===");

        // 1. 检查全局数据
        MainRoleInfo mainRoleInfo = Global.Instance.MRinfo;
        if (mainRoleInfo == null)
        {
            Debug.LogError("OnUpgradeClick: 主角信息为空");
            return;
        }

        Debug.Log($"角色ID: {mainRoleInfo.BaseInfo.RoleId}, 技能ID: {_skillId}");

        // 2. 检查网络连接
        if (NetSocketMgr.Client == null)
        {
            Debug.LogError("OnUpgradeClick: NetSocketMgr.Client 为空");
            return;
        }

        if (!NetSocketMgr.Client.IsConnected)
        {
            Debug.LogError("OnUpgradeClick: 网络未连接");
            TipsMgr.Instance?.ShowSystemTips("网络未连接");
            return;
        }

        Debug.Log("网络连接正常");

        // 3. 构造请求
        UpgradeSkillReq req = new UpgradeSkillReq
        {
            RoleId = mainRoleInfo.BaseInfo.RoleId,
            SkillId = _skillId
        };

        Debug.Log($"构造请求: {req}");

        // 4. 检查协议号
        Debug.Log($"使用的协议号: {NetDefine.CMD_UpgradeSkillReqCode}");

        // 检查协议号
        Debug.Log($"使用的协议号: {NetDefine.CMD_UpgradeSkillReqCode}");

        // 打印所有协议号以便调试
        Debug.Log($"CMD_UpgradeSkillReqCode 实际值: {NetDefine.CMD_UpgradeSkillReqCode}");
        Debug.Log($"CMD_UpgradeSkillRetCode 实际值: {NetDefine.CMD_UpgradeSkillRetCode}");

        // 5. 发送请求
        try
        {
            ByteString data = req.ToByteString();
            Debug.Log($"请求数据: {req}");
            Debug.Log($"数据大小: {data.Length} 字节");

            // 打印要发送的完整数据
            Debug.Log($"完整BasePackage: ProtoCode={NetDefine.CMD_UpgradeSkillReqCode}, DataLength={data.Length}");

            // 禁用按钮，防止重复点击
            if (_btnUpgrade != null)
            {
                _btnUpgrade.interactable = false;
            }

            NetSocketMgr.Client.SendData(NetDefine.CMD_UpgradeSkillReqCode, data);
            Debug.Log("请求发送成功");

            // 3秒后重新启用按钮
            StartCoroutine(ReenableButtonAfterDelay(3.0f));
        }
        catch (Exception ex)
        {
            Debug.LogError($"发送请求异常: {ex.Message}\n{ex.StackTrace}");

            // 重新启用按钮
            if (_btnUpgrade != null)
            {
                _btnUpgrade.interactable = true;
            }
        }
    }

    private IEnumerator ReenableButtonAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_btnUpgrade != null)
        {
            _btnUpgrade.interactable = true;
        }
    }

    private void SendUpgradeRequest(int skillId)
    {
        Debug.Log($"请求升级技能: {skillId}");
        // 这里调用您的网络发送代码
        // 例如：NetworkManager.Instance.SendUpgradeSkill(skillId);

        // 临时演示：直接更新本地数据
        if (Global.Instance.AllSkills.ContainsKey(skillId))
        {
            Global.Instance.AllSkills[skillId].Level += 1;
            Global.Instance.MRinfo.SkillUpPoint -= 1;

            // 刷新UI
            RefreshUI(Global.Instance.AllSkills[skillId]);

        }
    }

}
