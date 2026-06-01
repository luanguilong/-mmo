using cfg;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GoodItemWidget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField, Header("物品图标")] private Image _imgIcon;
    [SerializeField, Header("物品特效")] private Image _imgFX;
    [SerializeField, Header("物品进入高亮")] private Image _imgEnter;

    [SerializeField, Header("物品名称")] private TMP_Text _texName;

    [SerializeField, Header("物品价格")] private TMP_Text _texPrice;

    private ItemInfo _itemInfo;
    public void RefreshUI(int itemId)
    {
        //后续通过itemId获取物品配置表里数据
        Debug.Log("itemid：" + itemId);

        _itemInfo = LubanMGR.Instance.GetItemInfoById(itemId);
        if (_itemInfo != null)
        {
            //设置图标
            ResourceManager.Instance.LoadSpriteAsync(_itemInfo.Icon, (sprite) =>
             {
                 if (sprite == null) { return; }
                 _imgIcon.sprite = sprite;
             });
            //设置名称
            _texName.SetText(_itemInfo.Name);
            Color gradeColor = Color.white;
            if (_itemInfo.Grade == 1)
            {

            }
            else if (_itemInfo.Grade == 2)
            {
                gradeColor = Color.green;
            }
            else if (_itemInfo.Grade == 3)
            {
                gradeColor = Color.blue;
            }
            else if (_itemInfo.Grade == 4)
            {
                gradeColor = Color.magenta;
            }
            else if (_itemInfo.Grade == 5)
            {
                _imgFX.gameObject.Show();
                gradeColor = new Color(0.6604f, 0.1475f, 0.2207f);
            }
            _texName.color = gradeColor;
            //设置价格
            _texPrice.SetText($"{_itemInfo.Price}");
        }
    }
    public void OnBuyBtnClicked()
    {
        TipsMgr.Instance.ShowBuyGoodsDialog(_itemInfo);
    }
    //鼠标进入
    public void OnPointerEnter(PointerEventData eventData)
    {
        _imgEnter.gameObject.Show();
        TipsMgr.Instance.ShowItemTips(eventData.position, _itemInfo);
    }
    //鼠标退出
    public void OnPointerExit(PointerEventData eventData)
    {
        _imgEnter.gameObject.Show(false);
        TipsMgr.Instance.CloseItemTips();
    }
}
