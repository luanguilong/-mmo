using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class InputStyle : MonoBehaviour
{
    [SerializeField, Header("占位符")] private TMP_Text _texPlacehoder;

    [SerializeField, Header("动画持续时间")] private float _duretion = 0.1f;

    [SerializeField, Header("动画偏移量")] private float _moveY = 35;

    private float _originalPosY;

    private void Start()
    {
        // 获取输入框组件
        TMP_InputField ipt = GetComponent<TMP_InputField>();
        if (ipt == null)
        {
            Debug.LogError("当前物体上没有 TMP_InputField 组件！");
            return; // 避免后续空引用错误
        }

        // 记录占位符原始Y位置
        _originalPosY = _texPlacehoder.rectTransform.anchoredPosition.y;

        // 初始状态：如果输入框有内容，占位符上移
        if (!string.IsNullOrEmpty(ipt.text))
        {
            MovePlaceholderUp();
        }

        // 输入框被选中时：占位符上移（仅当内容为空时）
        ipt.onSelect.AddListener((str) =>
        {
            if (string.IsNullOrEmpty(ipt.text))
            {
                MovePlaceholderUp();
            }
        });

        // 输入框失去焦点时：如果内容为空，占位符回到原始位置
        ipt.onDeselect.AddListener((str) =>
        {
            if (string.IsNullOrEmpty(ipt.text))
            {
                MovePlaceholderDown();
            }
        });

        // 额外补充：输入内容变化时自动调整占位符位置
        ipt.onValueChanged.AddListener((text) =>
        {
            if (string.IsNullOrEmpty(text))
            {
                // 内容为空时，根据是否选中决定位置
                if (ipt.isFocused)
                    MovePlaceholderUp();
                else
                    MovePlaceholderDown();
            }
            else
            {
                // 有内容时强制上移
                MovePlaceholderUp();
            }
        });
    }

    // 占位符上移（封装成方法，避免重复代码）
    private void MovePlaceholderUp()
    {
        _texPlacehoder.rectTransform.DOAnchorPosY(_originalPosY + _moveY, _duretion);
    }

    // 占位符下移到原始位置
    private void MovePlaceholderDown()
    {
        _texPlacehoder.rectTransform.DOAnchorPosY(_originalPosY, _duretion);
    }

    private void OnDestroy()
    {
        // 清理当前脚本所有相关的 DOTween 动画（关键代码）
        DOTween.KillAll(false); // false 表示不强制终止正在播放的动画，平稳清理
        // 或者更精准：只清理当前物体及子物体的动画（推荐）
        // transform.DOKill(false);
    }
}