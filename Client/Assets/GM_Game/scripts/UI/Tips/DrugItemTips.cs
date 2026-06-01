using cfg;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DrugItemTips : ItemTipsBase
{
    [SerializeField, Header("สนำร")] private TMP_Text _texAttr;

    public override void RefreshUI(ItemInfo itemInfo)
    {
        base.RefreshUI(itemInfo);
        _texAttr.SetText(itemInfo.Attribute);


    }
}
