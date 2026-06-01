using Cinemachine;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using static Cinemachine.CinemachineImpulseDefinition;


public class CameraMGR : MonoBehaviour
{
    public static CameraMGR Instance;
    private CinemachineImpulseSource _cinemachineImpulseSource;
    private CinemachineFreeLook _cinemachine;
    private Mouse _mouse;

    private RoleCtrlBase _mainRole;

    // 保存原始的LookAt位置
    private Vector3 _originalLookAtPos;

    //打开角色属性window时候，记录相机轨道数据
    private float _orbiteOffset;//
    //打开角色属性window时候，记录角色的旋转信息
    private float _roleRoateY;
    private float _cinemYAxis;

    // 保存背包打开时的LookAt位置
    private Vector3 _knapsackLookAtPos;
    // 保存游戏原始状态（未打开任何界面时的完整状态）
    private float _gameOrbitOffset;
    private float _gameRoleRoateY;
    private float _gameCinemYAxis;


    [Header("滚轮缩放灵敏度")]
    public float scrollSensitivity = 10f;


    private void Awake()
    {
        Instance = this;
        _cinemachine = GetComponent<CinemachineFreeLook>();
        _cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        _mouse = Mouse.current;
        SetOrbites(6);
    }



    public void InitCamera(RoleCtrlBase mainRole)
    {
        //获取当前角色信息
        MainRoleInfo mrInfo = Global.Instance.MRinfo;
        if (mrInfo != null)
        {
            System.Numerics.Vector3 offset = mrInfo.CameraOffset.ToVector3();
            _cinemachine.m_XAxis.Value = offset.X;
            _cinemachine.m_YAxis.Value = offset.Y;
            //SetOrbites(offset.Z);
        }

        _mainRole = mainRole;
        //摄像机跟随对象
        _cinemachine.Follow = mainRole.transform;
        //摄像机朝向对象
        _cinemachine.LookAt = mainRole._lookAt;

    }

    private void Update()
    {
        //判断点击的是否是ui
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (_isOpenRoleAttrWindow) { return; }
        if (_mouse.scroll.y.ReadValue() != 0)
        {
            // 核心：用scrollSensitivity控制缩放幅度
            float newHeight = _cinemachine.m_Orbits[0].m_Height - _mouse.scroll.y.ReadValue() * scrollSensitivity * Time.deltaTime;
            SetOrbites(newHeight);
        }

        //摄像机旋转功能
        CameraRotation();
    }
    // 拆分缩放逻辑，更清晰
    //摄像机旋转
    private void CameraRotation()
    {
        //鼠标右键按下的时候
        if (_mouse.rightButton.isPressed)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            if (_mouse.delta.ReadValue() != Vector2.zero)
            {
                _cinemachine.m_YAxis.Value -= _mouse.delta.ReadValue().y * Time.deltaTime * _yAxisSpeed;
                _cinemachine.m_XAxis.Value += _mouse.delta.ReadValue().x * Time.deltaTime * _xAxisSpeed;
            }
        }

        //抬起时候
        if (_mouse.rightButton.wasReleasedThisFrame)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void ImpulseScreen(float duration = 2, float force = 0.2f, ImpulseShapes impulseShape = ImpulseShapes.Explosion)
    {
        //震屏持续时间
        _cinemachineImpulseSource.m_ImpulseDefinition.m_ImpulseDuration = duration;
        _cinemachineImpulseSource.m_ImpulseDefinition.m_ImpulseShape = impulseShape;
        _cinemachineImpulseSource.GenerateImpulseWithForce(force);

    }

    [SerializeField] private float _yAxisSpeed = 0.02f;
    [SerializeField] private float _xAxisSpeed = 5f;
    [SerializeField] private float _delatTimer = 0.6f;

    private void SetOrbites(float offset)
    {
        offset = Mathf.Clamp(offset, 0.7f, 25f);
        // 调整轨道倍率，影响缩放后的视角比例

        DOTween.To(() => _cinemachine.m_Orbits[0].m_Height, x => _cinemachine.m_Orbits[0].m_Height = x, offset, _delatTimer);
        DOTween.To(() => _cinemachine.m_Orbits[0].m_Radius, x => _cinemachine.m_Orbits[0].m_Radius = x, offset * 1.5f, _delatTimer);

        DOTween.To(() => _cinemachine.m_Orbits[1].m_Height, x => _cinemachine.m_Orbits[1].m_Height = x, offset * 0.5f, _delatTimer);
        DOTween.To(() => _cinemachine.m_Orbits[1].m_Radius, x => _cinemachine.m_Orbits[1].m_Radius = x, offset * 0.8f, _delatTimer);

        DOTween.To(() => _cinemachine.m_Orbits[2].m_Radius, x => _cinemachine.m_Orbits[2].m_Radius = x, offset * 0.3f, _delatTimer);
    }


    //是否打开了角色属性Window
    public bool _isOpenRoleAttrWindow;
    //是否打开了背包window
    private bool isOpenKnapsackWindow;


    private RectTransform _roleAttrWindowRectTrans;
    //
    public void RoleAttrWindowAngle(WindowBase roleAttrWindow)
    {
        _roleAttrWindowRectTrans = roleAttrWindow.transform as RectTransform;
        if (roleAttrWindow.gameObject.activeSelf)//如果打开角色属性window。切换视角
        {
            _orbiteOffset = _cinemachine.m_Orbits[0].m_Height;
            _roleRoateY = _mainRole.transform.localEulerAngles.y;
            _cinemYAxis = _cinemachine.m_YAxis.Value;

            // 关键修改：根据背包是否打开来决定保存哪个LookAt位置
            if (isOpenKnapsackWindow)
            {
                // 如果背包已经打开，保存背包的LookAt位置到_knapsackLookAtPos
                _knapsackLookAtPos = _cinemachine.LookAt.localPosition;
                // 保存背包状态到_originalLookAtPos（因为要从人物属性恢复到背包）
                _originalLookAtPos = _knapsackLookAtPos;
            }
            else
            {
                // 如果背包没打开，保存当前游戏状态的LookAt位置
                _originalLookAtPos = _cinemachine.LookAt.localPosition;
            }

            _isOpenRoleAttrWindow = true;

            if (isOpenKnapsackWindow)
            {
                ToggleAngle(8, Camera.main.transform.localEulerAngles.y + 180, 0.2f, new Vector3(0, 0.85f), 460);
            }
            else
            {
                ToggleAngle(8, Camera.main.transform.localEulerAngles.y + 180, 0.2f, new Vector3(0.8f, 0.85f), 800);
            }

        }
        else
        {
            //如果关闭角色属性window，恢复视角
            RecoverAngle();
        }
    }

    //恢复视角
    public void RecoverAngle()
    {
        if (_isOpenRoleAttrWindow)
        {
            _isOpenRoleAttrWindow = false;
            // 根据背包是否打开来决定恢复到哪个LookAt位置
            Vector3 targetLookAtPos;
            if (isOpenKnapsackWindow)
            {
                // 如果背包还开着，恢复到背包的LookAt位置
                targetLookAtPos = _knapsackLookAtPos;
            }
            else
            {
                // 如果背包也关了，恢复到原始游戏状态的LookAt位置
                targetLookAtPos = _originalLookAtPos;
            }
            ToggleAngle(_orbiteOffset, _roleRoateY, _cinemYAxis, targetLookAtPos, 460);
        }
    }

    private void ToggleAngle(float cinemOffset, float roleRoletateY, float cineYAxis, Vector3 lookAtPos, float roleAttrWindowOffset)
    {
        // 在设置轨道前，先完成当前的所有动画
        // 修改：只停止轨道相关的动画，避免停止所有动画
        DOTween.Kill(_cinemachine.m_Orbits[0]);
        DOTween.Kill(_cinemachine.m_Orbits[1]);
        DOTween.Kill(_cinemachine.m_Orbits[2]);

        //1.设置轨道数据
        SetOrbites(cinemOffset);
        //2设置角色旋转，朝向摄像机
        _mainRole.transform.localEulerAngles = new Vector3(0, roleRoletateY);
        //3/设置cinemachine的y axis
        _cinemachine.m_YAxis.Value = cineYAxis;
        //设置lookat对象的位置信息
        _cinemachine.LookAt.localPosition = lookAtPos;
        //设置角色属性window的偏移量
        _roleAttrWindowRectTrans.DOAnchorPos(new Vector2(roleAttrWindowOffset, 0), _delatTimer);
    }

    //打开window的视角
    public void knapsackWindowAngle(WindowBase knapsackWindow)
    {
        // 新增：在打开背包时，保存游戏原始状态
        if (knapsackWindow.gameObject.activeSelf && !isOpenKnapsackWindow)
        {
            // 只有当背包从关闭变为打开时，才保存游戏原始状态
            _gameOrbitOffset = _cinemachine.m_Orbits[0].m_Height;
            _gameRoleRoateY = _mainRole.transform.localEulerAngles.y;
            _gameCinemYAxis = _cinemachine.m_YAxis.Value;
        }

        isOpenKnapsackWindow = knapsackWindow.gameObject.activeSelf;

        // 当关闭背包时，也需要恢复正确的LookAt位置
        if (!isOpenKnapsackWindow && !_isOpenRoleAttrWindow)
        {
            // 如果两个窗口都关闭了，恢复原始游戏视角
            // 修改：使用保存的游戏原始状态
            ToggleAngle(_gameOrbitOffset, _gameRoleRoateY, _gameCinemYAxis, _originalLookAtPos, 460);
            return;
        }

        if (_isOpenRoleAttrWindow) //角色属性window已经打开了
        {
            ToggleAngle(8, Camera.main.transform.localEulerAngles.y + 180, 0.2f, new Vector3(0, 0.85f), 460);
        }
        else
        {
            ToggleAngle(8, Camera.main.transform.localEulerAngles.y + 180, 0.2f, new Vector3(-0.5f, 0.85f), 800);
        }
    }
}