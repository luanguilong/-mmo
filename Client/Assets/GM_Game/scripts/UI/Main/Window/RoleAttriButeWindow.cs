using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using YooAsset;

public class RoleAttriButeWindow : WindowBase, IDragHandler
{
    [SerializeField, Header("角色名称")] private TMP_Text _texNickName;
    [SerializeField, Header("角色等级")] private TMP_Text _texLevel;
    [SerializeField, Header("角色职业")] private TMP_Text _texJob;

    [SerializeField, Header("角色生命值")] private Slider _sliderHP;
    [SerializeField, Header("角色生命值文本")] private TMP_Text _texHP;

    [SerializeField, Header("角色法力值")] private Slider _sliderMP;
    [SerializeField, Header("角色法力值文本")] private TMP_Text _texMP;

    [SerializeField, Header("角色经验值")] private Slider _sliderEXP;
    [SerializeField, Header("角色经验值文本")] private TMP_Text _texEXP;


    [SerializeField, Header("角色攻击力")] private TMP_Text _texatk;
    [SerializeField, Header("角色防御力")] private TMP_Text _texdef;
    [SerializeField, Header("角色暴击率")] private TMP_Text _texcrit;
    [SerializeField, Header("角色闪避")] private TMP_Text _texdodge;
    [SerializeField, Header("角色命中")] private TMP_Text _texhit;
    [SerializeField, Header("角色穿透力")] private TMP_Text _texPenet;

    [SerializeField, Header("已经穿戴的装备slot的父组件")] private Transform _transEquips;

    private RectTransform _transRect;
    private Dictionary<int, EquipSlotWidget> _slotDic = new Dictionary<int, EquipSlotWidget>();

    public override void InitWindow()
    {
        _transRect = transform as RectTransform;

        MainRoleInfo mrInfo = Global.Instance.MRinfo;
        if (mrInfo != null)
        {
            //设置昵称
            _texNickName.SetText(mrInfo.BaseInfo.Nickname);
            //设置等级
            _texLevel.SetText(mrInfo.BaseInfo.Level.ToString());
            //设置职业
            if (mrInfo.BaseInfo.JobId == 1)
            {
                _texJob.SetText("被遗忘者");
            }

            // HP - 修正整数除法问题
            if (mrInfo.BaseInfo.MaxHp > 0) // 加上安全判断，防止除0
            {
                float hp = (float)mrInfo.BaseInfo.CurrHp / mrInfo.BaseInfo.MaxHp;
                _sliderHP.value = hp;
                // 格式化显示：保留1位小数
                _texHP.SetText($"{mrInfo.BaseInfo.CurrHp}/{mrInfo.BaseInfo.MaxHp}  ({hp:P0})");
                // {hp:P1} 是百分比格式，显示"50.0%"
            }
            else
            {
                _sliderHP.value = 0;
                _texHP.SetText("0/0 (0%)");
            }

            // MP - 同样修正
            if (mrInfo.BaseInfo.MaxMp > 0)
            {
                float mp = (float)mrInfo.BaseInfo.CurrMp / mrInfo.BaseInfo.MaxMp;
                _sliderMP.value = mp;
                _texMP.SetText($"{mrInfo.BaseInfo.CurrMp}/{mrInfo.BaseInfo.MaxMp}  ({mp:P0})");
            }
            else
            {
                _sliderMP.value = 0;
                _texMP.SetText("0/0 (0%)");
            }

            // EXP - 注意：经验值可能不是百分比，需要看具体设计
            float exp = mrInfo.Exp / 100f; // 加f变成浮点数
            _sliderEXP.value = exp;
            _texEXP.SetText($"{mrInfo.Exp}/100  ({exp:P0})");


            //战斗相关
            //攻击力
            _texatk.SetText($"{mrInfo.BaseInfo.Akt}");
            //防御力
            _texdef.SetText($"{mrInfo.BaseInfo.Def}");
            //暴击率
            _texcrit.SetText($"{mrInfo.BaseInfo.Crit}%");
            //闪避率
            _texdodge.SetText($"{mrInfo.BaseInfo.Dodge}%");
            //命中率
            _texhit.SetText($"{mrInfo.BaseInfo.Hit}%");
            //穿透力
            _texPenet.SetText($"{mrInfo.BaseInfo.Penet}%");
        }
    }
    private void Start()
    {
        _transRect = transform as RectTransform;
    }

    public override void RefreshUI(object obj)
    {
        RepeatedField<RoleWearEquipSlot> roleWearEquipLs = obj as RepeatedField<RoleWearEquipSlot>;
        if (roleWearEquipLs == null) { return; }
        //生成已经穿戴的装备slot数据
        Debug.Log("RoleAttriButeWindow::RefreshUI::" + roleWearEquipLs.ToString());
        AddWeraEquipSlot(roleWearEquipLs);
    }


    /// <summary>
    /// 添加穿戴装备slot
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>
    private void AddWeraEquipSlot(RepeatedField<RoleWearEquipSlot> roleWearEquipLs)
    {

        Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabPath}UI prefabs/equipslotWidget")
            .Completed += (AssetOperationHandle handle) =>
            {

                for (int i = 0; i < roleWearEquipLs.Count; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null) { return; }
                    go.SetParent(_transEquips);

                    EquipSlotWidget widget = go.GetComponent<EquipSlotWidget>();
                    if (widget != null)
                    {
                        _slotDic.Add(roleWearEquipLs[i].SlotNo, widget);
                        widget.RefreshUI(roleWearEquipLs[i]);
                    }
                    //todo
                }


            };
    }


    //拖拽中事件
    public void OnDrag(PointerEventData eventData)
    {
        _transRect.anchoredPosition += eventData.delta;
    }

    internal void UpdataRoleWearEquipSlot(RoleWearEquipSlot wearEquipSlot)
    {
        if (wearEquipSlot != null)
        {
            _slotDic[wearEquipSlot.SlotNo].RefreshUI(wearEquipSlot);
        }
    }
}
