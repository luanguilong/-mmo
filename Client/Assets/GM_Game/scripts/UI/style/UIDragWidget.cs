using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class UIDragWidget : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Image _imgDrag;
    //默认父组件
    public Transform _deflutParent;
    //拖拽的类型
    public DragType _dragType;

    //拖拽时候，在过程中，有可能被其他的ui当中，所以在拖拽的过程中，把他父组件设置为canvas
    private Canvas _canvas;

    private CanvasGroup _canvasGroup;

    private RectTransform _rectTransform;

    private void Start()
    {
        _rectTransform = transform as RectTransform;
        _imgDrag = GetComponent<Image>();
        _deflutParent = transform.parent;
        _canvas = UIRoot.Instance._canvs;
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    //开始拖拽事件
    public void OnBeginDrag(PointerEventData eventData)
    {
        //启动射线检测
        _canvasGroup.blocksRaycasts = false;
        gameObject.SetParent(_canvas.transform);
    }
    //拖拽中事件
    public void OnDrag(PointerEventData eventData)
    {
        _rectTransform.anchoredPosition = UIRoot.Instance.ScreenPointToViewPoint(eventData.position);
    }
    //拖拽结束事件
    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.blocksRaycasts = true;
        if (transform.parent == _canvas.transform)
        {
            gameObject.SetParent(_deflutParent);
        }
    }
}
