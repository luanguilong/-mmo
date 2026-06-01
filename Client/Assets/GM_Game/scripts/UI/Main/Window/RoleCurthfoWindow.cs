using Google.Protobuf.Collections;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.UIElements;
using YooAsset;
/**
 * Title:角色信息窗口
 * Description:头像信息，昵称，职业等级，HP,MP。
 */

public class RoleCurthfoWindow : WindowBase
{
    [SerializeField, Header("头像信息")] private Image _imgHead;
    [SerializeField, Header("角色昵称")] private TMP_Text _texNickname;
    [SerializeField, Header("职业")] private TMP_Text _texJob;
    [SerializeField, Header("等级")] private TMP_Text _texLevel;

    [SerializeField, Header("角色血量信息")] private Slider _sliderHP;
    [SerializeField, Header("hp")] private TMP_Text _texHP;

    [SerializeField, Header("角色法力值信息")] private Slider _sliderMP;
    [SerializeField, Header("mp")] private TMP_Text _texMP;

    [SerializeField, Header("技能槽父组件")] private Transform _skillSlotParent;

    private bool _isSlotCreated = false;

    private string[] _skillKey = { "Q", "E", "R", "F", "1", "2", "3", "4", "5", "6", };

    private Dictionary<string, SkillSlotWidget> _slotDic = new Dictionary<string, SkillSlotWidget>();

    private Subject<Dictionary<string, SkillSlotWidget>> _sub = new Subject<Dictionary<string, SkillSlotWidget>>();
    public override void InitWindow()
    {
        if (_isSlotCreated) return;
        UpdateRoleInfo();
        //加载Prefab资源   SkillSlotWidget
        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/SkillSlotWidget")
                .Completed += (AssetOperationHandle handle) =>
                {
                    for (int i = 0; i < _skillKey.Length; i++)
                    {
                        //SkillsoltWidget
                        GameObject go = handle.InstantiateSync();
                        if (go == null) { return; }
                        //设置父组件，位置，旋转，缩放
                        go.SetParent(_skillSlotParent);

                        SkillSlotWidget widget = go.GetComponent<SkillSlotWidget>();// 获取 SkillSlotWidget 组件
                        if (widget != null)
                        {
                            _slotDic.Add(_skillKey[i], widget);
                            widget.SetKey(_skillKey[i]);
                        }
                    }
                    _isSlotCreated = true;
                    _sub.OnNext(_slotDic);
                };
    }

    /// <summary>
    /// 服务端返回角色技能信息
    /// </summary>
    /// <param name="obj"></param>
    public override void RefreshUI(object obj)
    {
        RepeatedField<RoleSkillInfo> roleSkillInfoLst = obj as RepeatedField<RoleSkillInfo>;
        if (roleSkillInfoLst != null)
        {
            if (_slotDic.Count > 0)
            {
                UpdateSlotWidget(roleSkillInfoLst);
            }
            else
            {
                //等待技能槽对象生成完毕后， 才可以更新UI
                _sub.First().Subscribe(_ => UpdateSlotWidget(roleSkillInfoLst));


                //_sub.Where(_ => _slotDic.Count > 0).Subscribe(_ =>
                //{
                //    UpdateSlotWidget(roleSkillInfoLst);
                //});
            }
        }
    }

    public void UpdateSlotWidget(RepeatedField<RoleSkillInfo> roleSkillInfoLst)
    {
        for (int i = 0; i < roleSkillInfoLst.Count; i++)
        {

            var skillInfo = roleSkillInfoLst[i];
            Debug.Log($"技能{i}: ID={skillInfo.SkillId}, 等级={skillInfo.Level}, 绑定键={skillInfo.BindKey}");


            if (roleSkillInfoLst[i].Level > 0 && !string.IsNullOrEmpty(roleSkillInfoLst[i].BindKey))
            {
                if (_slotDic.ContainsKey(roleSkillInfoLst[i].BindKey))
                {
                    Debug.Log($"刷新技能槽: {skillInfo.BindKey}");
                    //刷新技能槽对象
                    _slotDic[roleSkillInfoLst[i].BindKey].RefreshUI(roleSkillInfoLst[i]);
                }
                else
                {
                    Debug.LogWarning($"找不到对应的技能槽: {skillInfo.BindKey}");
                }
            }
        }
    }

    /// <summary>
    /// 更新角色信息
    /// </summary>
    /// <param name="obj"></param>
    public void UpdateRoleInfo()
    {
        //TODO  服务端返回角色相关的数据后， 才可以更新UI
        MainRoleInfo mrInfo = Global.Instance.MRinfo;
        if (mrInfo != null)
        {
            string headPath = "";
            string jobStr = "";
            if (mrInfo.BaseInfo.JobId == 1)//被遗忘者
            {
                headPath = "Icon/4";
                jobStr = "被遗忘者";
            }
            //else if{mrInfo.JobId==2 }


            ResourceManager.Instance.LoadSpriteAsync(headPath, (Sprite sprite) =>
            {
                if (sprite == null) { return; }
                Transform imgHeadTrans = _imgHead.transform.Find("img_head");
                if (imgHeadTrans != null)
                {
                    Image targetImgHead = imgHeadTrans.GetComponent<Image>();
                    if (targetImgHead != null)
                    {
                        targetImgHead.sprite = sprite;

                    }
                }
            });

            //设置昵称
            _texNickname.SetText(mrInfo.BaseInfo.Nickname);
            //设置职业和等级
            _texJob.SetText(jobStr);
            _texLevel.SetText("Lv." + mrInfo.BaseInfo.Level.ToString());

            //设置角色生命值
            int displayHp = mrInfo.BaseInfo.CurrHp;
            if (Global.Instance != null && Global.Instance.IsAwaitingRevive)
                displayHp = 0;
            float hp = 0f;
            if (mrInfo.BaseInfo.MaxHp > 0)
            {
                hp = (float)displayHp / mrInfo.BaseInfo.MaxHp;
            }
            if (_sliderHP != null)
            {
                _sliderHP.minValue = 0f;
                _sliderHP.maxValue = 1f;
            }
            _sliderHP.value = hp;
            _texHP.SetText($"{displayHp}/{mrInfo.BaseInfo.MaxHp}    {(int)(hp * 100)}%");

            //设置角色法力值
            float mp = 0f;
            if (mrInfo.BaseInfo.MaxMp > 0)
            {
                mp = (float)mrInfo.BaseInfo.CurrMp / mrInfo.BaseInfo.MaxMp;
            }
            if (_sliderMP != null)
            {
                _sliderMP.minValue = 0f;
                _sliderMP.maxValue = 1f;
            }
            _sliderMP.value = mp;
            _texMP.SetText($"{mrInfo.BaseInfo.CurrMp}/{mrInfo.BaseInfo.MaxMp}    {(int)(mp * 100)}%");
        }


    }
}
