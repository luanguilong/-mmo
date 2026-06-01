using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniMapWindow : MonoBehaviour
{
    [SerializeField, Header("小地图背景图片")] private Image _imgMiniMap;
    [SerializeField, Header("小地图指示标图片")] private Image _imgArrow;

    //原理：minimaphelp在mapbox下面，xyz的正负0.5对应边缘，修改图片为1024x1024，获取主角位置，根据比例计算指示标在地图位置实现功能

    [SerializeField] private RoleCtrlBase _mainRole;

    private MiniMapHelp _mapHelper;
    //小地图背景图片大小
    private float _mapSize = 1024;

    private void Start()
    {
        _mapHelper = MiniMapHelp.instance;

    }

    private void Update()
    {
        // 添加空值检查
        if (_mapHelper == null)
        {
            _mapHelper = MiniMapHelp.instance;
            return; // 如果_mapHelper仍然为空，跳过这一帧
        }
        if (_mainRole != null)
        {
            _mapHelper.transform.position = _mainRole.transform.position;
            //实时跟新小地图的位置，根据角色信息位置来更新
            _imgMiniMap.rectTransform.anchoredPosition = new Vector2(_mapHelper.transform.localPosition.x * -_mapSize, _mapHelper.transform.localPosition.z * -_mapSize);

            //实时更新箭头图片的旋转信息，根据角色的旋转来
            _imgArrow.transform.localEulerAngles = new Vector3(0, 0, 360 - _mainRole.transform.localEulerAngles.y + 90);

        }
        else
        {
            _mainRole = Global.Instance.MRCtrl;
        }
    }


    public void OnPlusBtnClicked()
    {
        _mapSize = Mathf.Clamp(_mapSize * 1.1f, 512, 2048);

        _imgMiniMap.rectTransform.sizeDelta = new Vector2(_mapSize, _mapSize);
    }

    public void OnDecPlusBtnClicked()
    {
        _mapSize = Mathf.Clamp(_mapSize / 1.1f, 512, 2048);
        _imgMiniMap.rectTransform.sizeDelta = new Vector2(_mapSize, _mapSize);
    }
}
