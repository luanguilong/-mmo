using cfg;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipItemTips : ItemTipsBase
{
    [SerializeField, Header("物品是否绑定")] private TMP_Text _txtBind;
    [SerializeField, Header("物品强化等级")] private TMP_Text _txtStrong;



    [SerializeField, Header("血量")] private TMP_Text _txtHp;
    [SerializeField, Header("蓝条")] private TMP_Text _txtMp;
    [SerializeField, Header("攻击")] private TMP_Text _txtAtk;
    [SerializeField, Header("防御")] private TMP_Text _txtDef;
    [SerializeField, Header("暴击")] private TMP_Text _txtCrit;
    [SerializeField, Header("闪避")] private TMP_Text _txtDodeg;
    [SerializeField, Header("命中")] private TMP_Text _txtHit;
    [SerializeField, Header("穿透")] private TMP_Text _txtPenet;

    public override void RefreshUI(ItemInfo itemInfo)
    {
        base.RefreshUI(itemInfo);

        //物品是否绑定
        if (itemInfo.BCanBind == 1)
        {
            _txtBind.SetText("已绑定");
        }
        else
        {
            _txtBind.SetText("未绑定");
        }

        //物品强化等级




        //属性加成
        if (itemInfo.HP > 0)
        {
            _txtHp.gameObject.Show();
            _txtHp.SetText($"HP+{itemInfo.HP}");
        }
        if (itemInfo.MP > 0)
        {
            _txtMp.gameObject.Show();
            _txtMp.SetText($"MP+{itemInfo.MP}");
        }
        if (itemInfo.Atk > 0)
        {
            _txtAtk.gameObject.Show();
            _txtAtk.SetText($"攻击力+{itemInfo.Atk}");
        }
        if (itemInfo.Def > 0)
        {
            _txtDef.gameObject.Show();
            _txtDef.SetText($"防御力+{itemInfo.Def}");
        }
        if (itemInfo.Crit > 0)
        {
            _txtCrit.gameObject.Show();
            _txtCrit.SetText($"暴击+{itemInfo.Crit}");
        }
        if (itemInfo.Dodeg > 0)
        {
            _txtDodeg.gameObject.Show();
            _txtDodeg.SetText($"闪避+{itemInfo.Dodeg}");
        }
        if (itemInfo.Hit > 0)
        {
            _txtHit.gameObject.Show();
            _txtHit.SetText($"命中+{itemInfo.Hit}");
        }
        if (itemInfo.Penet > 0)
        {
            _txtPenet.gameObject.Show();
            _txtPenet.SetText($"穿透+{itemInfo.Penet}");
        }

    }
}
