using cfg;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemTipsBase : MonoBehaviour
{
    [SerializeField, Header("物品图标")] protected Image _imgIcon;
    [SerializeField, Header("物品名称")] protected TMP_Text _txtName;
    [SerializeField, Header("物品评级")] protected TMP_Text _txtType;

    [SerializeField, Header("物品介绍")] protected TMP_Text _txtDesc;


    [SerializeField, Header("等级")] protected TMP_Text _txtLevel;
    [SerializeField, Header("职业")] protected TMP_Text _txtJob;

    [SerializeField, Header("售出价格")] protected TMP_Text _txtSellPrice;

    [SerializeField, Header("来源1")] protected Image _imgSource1;
    [SerializeField, Header("来源1文本")] protected TMP_Text _texSource1;
    [SerializeField, Header("来源2")] protected Image _imgSource2;
    [SerializeField, Header("来源2文本")] protected TMP_Text _texSource2;
    [SerializeField, Header("来源3")] protected Image _imgSource3;
    [SerializeField, Header("来源3文本")] protected TMP_Text _texSource3;
    public virtual void RefreshUI(ItemInfo itemInfo)
    {
        //设置物品图标
        ResourceManager.Instance.LoadSpriteAsync(itemInfo.Icon, (Sprite sprite) =>
        {
            if (sprite == null) { return; }
            _imgIcon.sprite = sprite;


        });
        //设置物品名称
        _txtName.SetText(itemInfo.Name);
        Color gradeColor = Color.white;
        string gradeStr = "";
        //物品评级
        if (itemInfo.Grade == 1)
        {
            gradeStr = "普通";
        }
        else if (itemInfo.Grade == 2)
        {
            gradeStr = "优秀";
            gradeColor = Color.green;
        }
        else if (itemInfo.Grade == 3)
        {
            gradeStr = "精良";
            gradeColor = Color.blue;
        }
        else if (itemInfo.Grade == 4)
        {
            gradeStr = "史诗";
            gradeColor = Color.magenta;
        }
        else if (itemInfo.Grade == 5)
        {
            gradeStr = "传说";
            gradeColor = new Color(0.6604f, 0.1475f, 0.2207f);
        }
        _txtName.color = gradeColor;
        //_texGrade.SetText(gradeStr);


        //物品类型
        string typeStr = "";
        if (itemInfo.Type == 1)
        {
            typeStr = "消耗品";
        }
        else if (itemInfo.Type == 10)
        {
            typeStr = "武器";
        }
        else if (itemInfo.Type == 11)
        {
            typeStr = "护甲";
        }
        else if (itemInfo.Type == 12)
        {
            typeStr = "披风";
        }
        else if (itemInfo.Type == 13)
        {
            typeStr = "护腕";
        }
        else if (itemInfo.Type == 14)
        {
            typeStr = "护腿";
        }
        else if (itemInfo.Type == 15)
        {
            typeStr = "头盔";
        }
        else if (itemInfo.Type == 16)
        {
            typeStr = "项链";
        }
        else if (itemInfo.Type == 17)
        {
            typeStr = "腰带";
        }
        else if (itemInfo.Type == 18)
        {
            typeStr = "戒指";
        }
        else if (itemInfo.Type == 19)
        {
            typeStr = "鞋子";
        }
        else if (itemInfo.Type == 20)
        {
            typeStr = "手镯";
        }
        else if (itemInfo.Type == 21)
        {
            typeStr = "饰品";
        }
        _txtType.SetText(typeStr);

        //物品简介
        _txtDesc.SetText(itemInfo.Desc);

        //等级要求
        _txtLevel.SetText($"等级要求：{itemInfo.NeedLevel}");
        //职业要求
        string jobStr = string.Empty;
        if (itemInfo.Job == 0)
        {
            jobStr = "无限制";
        }
        else if (itemInfo.Job == 1)
        {
            jobStr = "被遗忘者";
        }
        _txtJob.SetText($"职业要求：{jobStr}");
        //售出价格
        _txtSellPrice.SetText($"售出价格：{itemInfo.Price / 2}");

        //物品来源
        string[] sourceArr = itemInfo.Source.Split('|');
        if (sourceArr.Length >= 1)
        {
            _imgSource1.gameObject.Show();
            _texSource1.SetText(sourceArr[0]);
        }
        if (sourceArr.Length >= 2)
        {
            _imgSource2.gameObject.Show();
            _texSource2.SetText(sourceArr[1]);
        }


        if (sourceArr.Length >= 3)
        {
            _imgSource3.gameObject.Show();
            _texSource3.SetText(sourceArr[2]);
        }
    }
}
