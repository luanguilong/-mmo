using cfg;
using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlotWidget : MonoBehaviour
{
    [SerializeField, Header("技能图标")] private Image _imgIcon;
    [SerializeField, Header("技能绑定按键")] private TMP_Text _texKey;
    [SerializeField, Header("cd")] private Image _imgMask;
    [SerializeField, Header("技能cd倒计时")] private TMP_Text _texCD;

    private Skillinfo _skillInfo;

    //private string _key;
    private string _key = "";  // 从数据库读取的绑定按键
    private int _skillId;

    private RoleSkillInfo _roleSkillInfo;

    // 按键到技能的映射（硬编码）
    private Dictionary<string, int> _keyToSkillId = new Dictionary<string, int>()
    {
        {"Q", 10010},  // 普通攻击
        {"E", 10040},  // 清风剑法
        {"R", 10050},  // 千影剑决
        {"1", 10060},  // 斩天剑
        {"2", 10070},  // 无限剑决
    };


    // 是否已注册网络监听
    private bool _isRegistered = false;

    private void EnsureSkillKeyEventBinding()
    {
        if (PlayerInputCtrl.Instance == null || _isRegistered) return;
        PlayerInputCtrl.Instance.SkillKeyEvent += BindSkillKey;
        _isRegistered = true;
    }

    /// <summary>
    /// 设置按键
    /// </summary>
    public void SetKey(string key)
    {
        _key = key;
        if (_texKey != null)
        {
            _texKey.SetText(key);
        }

        // 关键修复：技能槽创建时只会先设置按键，不一定立刻有服务端BindKey/技能信息。
        // 这里用本地映射先把技能ID/配置绑定起来，保证后续升级通知能命中该槽位。
        TryBindSkillFromKey();

        Debug.Log($"SkillSlotWidget设置按键: {key}");
    }

    private void TryBindSkillFromKey()
    {
        if (string.IsNullOrEmpty(_key)) return;

        if (_keyToSkillId.TryGetValue(_key, out int mappedSkillId))
        {
            _skillId = mappedSkillId;
            _skillInfo = LubanMGR.Instance.GetSkillinfo(_skillId);

            // 如果还没拿到服务端RoleSkillInfo，先创建一个占位（默认0级，等待升级通知/服务端刷新）
            _roleSkillInfo ??= new RoleSkillInfo { SkillId = _skillId, Level = 0 };

            // 如果能拿到技能配置，提前显示图标/冷却文本（解锁状态仍由等级决定）
            if (_skillInfo != null)
            {
                ResourceManager.Instance.LoadSpriteAsync(_skillInfo.Icon, (Sprite sprite) =>
                {
                    if (sprite == null || _imgIcon == null) { return; }
                    _imgIcon.gameObject.Show();
                    _imgIcon.sprite = sprite;
                });

                if (_texCD != null)
                {
                    _texCD.SetText($"{_skillInfo.CDTime}");
                }
            }

            UpdateUnlockState(_roleSkillInfo.Level);

            // 关键修复：技能从0级升级时可能不会经过RefreshUI，这里提前保证按键事件已绑定
            if (_roleSkillInfo.Level > 0)
            {
                EnsureSkillKeyEventBinding();
            }
        }
    }

    public void RefreshUI(RoleSkillInfo roleSkillInfo)
    {

        //todo 因为需要以后配置了技能表后，再来完善
        _roleSkillInfo = roleSkillInfo;
        _skillId = roleSkillInfo.SkillId;
        Debug.Log($"SkillSlotWidget刷新UI: 技能ID={_skillId}, 等级={roleSkillInfo.Level}");
        _skillInfo = LubanMGR.Instance.GetSkillinfo(roleSkillInfo.SkillId);
        if (_skillInfo != null)
        {
            //根据当前技能槽 绑定键盘按键
            EnsureSkillKeyEventBinding();
            //更新技能图标
            ResourceManager.Instance.LoadSpriteAsync(_skillInfo.Icon, (Sprite sprite) =>
            {
                if (sprite == null) { return; }
                _imgIcon.gameObject.Show();
                _imgIcon.sprite = sprite;
            });

            _texCD.SetText($"{_skillInfo.CDTime}");

            // 根据技能等级设置解锁状态
            UpdateUnlockState(roleSkillInfo.Level);

            // 设置绑定按键显示
            // 这里应该从数据库读取绑定按键，暂时使用硬编码映射
            UpdateBindKeyDisplay();
        }
    }

    /// <summary>
    /// 更新绑定按键显示
    /// </summary>
    private void UpdateBindKeyDisplay()
    {
        // 查找对应的按键
        foreach (var kvp in _keyToSkillId)
        {
            if (kvp.Value == _skillId)
            {
                SetKey(kvp.Key);
                return;
            }
        }

        // 如果没有找到对应按键，清空显示
        if (_texKey != null)
        {
            _texKey.SetText("");
        }
    }
    /// <summary>
    /// 更新解锁状态
    /// </summary>
    private void UpdateUnlockState(int skillLevel)
    {
        // 技能等级大于0表示已解锁
        bool isUnlocked = skillLevel > 0;

        // 你想要的效果：等级=0 时整个技能槽隐藏
        if (!isUnlocked)
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
            Debug.Log($"技能{_skillId} 未解锁，隐藏技能槽，等级={skillLevel}");
            return;
        }
        else
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }

        // 你想要的效果：等级=0 时隐藏图标与CD文本
        if (_imgIcon != null)
        {
            _imgIcon.gameObject.Show(isUnlocked);
        }
        if (_texCD != null)
        {
            _texCD.gameObject.Show(isUnlocked);
        }

        // 这个mask在本项目里同时承担“锁定遮罩/技能CD遮罩”的角色，会导致显示混乱。
        // 这里统一约定：mask只用于“技能CD中”的覆盖层；未解锁时直接隐藏。
        if (_imgMask != null)
        {
            if (!isUnlocked)
            {
                _imgMask.gameObject.Show(false);
                _imgMask.fillAmount = 0f;
            }
            else
            {
                // 已解锁但不在CD时，也应隐藏（CD开始时会在BindSkillKey里显示）
                if (!_isCd)
                {
                    _imgMask.gameObject.Show(false);
                    _imgMask.fillAmount = 0f;
                }
            }
        }

        // 已解锁日志可按需保留/删除
    }

    /// <summary>
    /// 接收技能升级通知
    /// </summary>
    public void OnSkillUpgraded(int newLevel)
    {
        Debug.Log($"SkillSlotWidget收到技能升级通知: 技能{_skillId} -> 等级{newLevel}");

        // 可能槽位还没走过RefreshUI（只SetKey），这里兜底保证有skillId/skillInfo
        if (_skillId == 0)
        {
            TryBindSkillFromKey();
        }

        // 更新技能等级
        _roleSkillInfo ??= new RoleSkillInfo { SkillId = _skillId, Level = 0 };
        _roleSkillInfo.Level = newLevel;

        // 确保技能配置/图标已加载（从0升到1时常见）
        if (_skillInfo == null && _skillId != 0)
        {
            _skillInfo = LubanMGR.Instance.GetSkillinfo(_skillId);
            if (_skillInfo != null)
            {
                ResourceManager.Instance.LoadSpriteAsync(_skillInfo.Icon, (Sprite sprite) =>
                {
                    if (sprite == null || _imgIcon == null) { return; }
                    _imgIcon.gameObject.Show();
                    _imgIcon.sprite = sprite;
                });
                if (_texCD != null)
                {
                    _texCD.SetText($"{_skillInfo.CDTime}");
                }
            }
        }

        // 更新解锁状态
        UpdateUnlockState(newLevel);

        // 关键修复：从未解锁升级到可用后，立刻确保按键可释放
        if (newLevel > 0)
        {
            EnsureSkillKeyEventBinding();
        }

        // 如果技能从0级升到1级（从未解锁到解锁），显示提示
        if (newLevel == 1)
        {
            if (_skillInfo != null)
            {
                TipsMgr.Instance?.ShowSystemTips($"技能{_skillInfo.Name}已解锁！");
            }
        }
    }



    //释放CD中，如果在CD 则不能释放技能
    private bool _isCd;
    //当前的CD时间
    private float _cdTimer;

    private IDisposable _dis;

    /// <summary>
    /// 释放技能
    /// </summary>
    /// <param name="obj"></param>
    private void BindSkillKey(string key)
    {

        if (!key.Equals(_key) || _skillInfo == null || _isCd) { return; }

        //开始释放
        if (Global.Instance.MRCtrl.UseSkill(_skillInfo))
        {
            //技能CD
            _isCd = true;
            _imgMask.gameObject.Show();
            _cdTimer = _skillInfo.CDTime;
            SkillCD();
        }


    }

    /// <summary>
    /// 技能CD
    /// </summary>
    private void SkillCD()
    {
        _dis = Observable.EveryUpdate().Subscribe(_ =>
        {

            if (_cdTimer > 0)
            { //cd中
                _cdTimer -= Time.deltaTime;

                if (_cdTimer > 1)
                {
                    _texCD.SetText($"{(int)_cdTimer}");
                }
                else
                {
                    _texCD.SetText(_cdTimer.ToString("0.0"));
                }

                _imgMask.fillAmount = _cdTimer / _skillInfo.CDTime;
            }
            else
            {//cd结束
                _cdTimer = 0;
                _isCd = false;
                _imgMask.gameObject.Show(false);
                _dis.Dispose();
            }
        });
    }
    /// <summary>
    /// 组件销毁时的清理
    /// </summary>
    private void OnDestroy()
    {
        // 注销键盘事件
        if (PlayerInputCtrl.Instance != null)
        {
            PlayerInputCtrl.Instance.SkillKeyEvent -= BindSkillKey;
        }
        _isRegistered = false;

        // 清理CD计时器
        _dis?.Dispose();
        _dis = null;

        Debug.Log($"SkillSlotWidget销毁: 技能ID={_skillId}");
    }

    /// <summary>
    /// 获取技能ID
    /// </summary>
    public int GetSkillId() => _skillId;

    /// <summary>
    /// 获取技能等级
    /// </summary>
    public int GetSkillLevel() => _roleSkillInfo?.Level ?? 0;

    /// <summary>
    /// 获取绑定按键
    /// </summary>
    public string GetBindKey() => _key;
}
