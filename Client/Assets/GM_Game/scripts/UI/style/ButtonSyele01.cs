using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
//按钮动效特效

public class ButtonSyele01 : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerUpHandler, IPointerDownHandler
{
    [SerializeField, Header("按钮的默认缩放")] private float _btnDefaultscale = 0.75f;
    [SerializeField, Header("按钮按下时候缩放")] private float _btnDownscale = 0.65f;

    [SerializeField, Header("UI特效对象")] GameObject _effectGo;

    //鼠标按下时触发
    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOScale(_btnDownscale, 0.05f);
    }

    //抬起时候
    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOScale(_btnDefaultscale, 0.05f);
    }

    //鼠标进入时

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_effectGo != null)
        {
            _effectGo.Show();
        }
    }
    //鼠标离开时

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_effectGo != null)//使得隐藏
        {
            _effectGo.gameObject.SetActive(false);
        }

    }


}
