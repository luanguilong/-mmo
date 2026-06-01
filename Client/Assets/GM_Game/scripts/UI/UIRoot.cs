using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
//ui和控制器的管理类
//管理所有的ui和控制器
public class UIRoot : MonoBehaviour, IPointerClickHandler
{
    public static UIRoot Instance;
    [SerializeField, Header("登录view")] private Loginview _loginView;
    public LoginCtrl LoginViewCtrl;

    [SerializeField, Header("创建角色view")] private CreateRoleView _createRoleView;
    public CreateRoleCtrl CreateRoleViewCtrl;

    [SerializeField, Header("主城场景相关view")] private MainView _mainView;
    public MainCtrl MainViewCtrl;

    [SerializeField, Header("加载相关相关view")] private LoadingView _loadingView;

    [SerializeField, Header("点击特效")] private ParticleSystem _clickFX;

    public Canvas _canvs;


    // 在UIRoot类中添加一个队列或延迟执行标志
    private Queue<Action> _pendingUIEvents;
    private bool _isMainCtrlInited = false;

    private void Awake()
    {
        Instance = this;
        //切换场景时候，不摧毁对象，保留
        DontDestroyOnLoad(this);

        _pendingUIEvents = new Queue<Action>(); // 初始化队列

        InitCtrl();
    }

    private void Start()
    {
        _canvs = GetComponentInChildren<Canvas>();
        SceneMGR.Instance.Init(_loadingView);
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (EventSystem.current.IsPointerOverGameObject())//是不是在ui界面
            {
                _clickFX.transform.localPosition = ScreenPointToViewPoint(Mouse.current.position.ReadValue());
                _clickFX.Play();
            }
        }
    }

    private void InitCtrl()
    {
        if (_loginView == null)
        {
            LoginViewCtrl = new LoginCtrl(_loginView);
        }
        LoginViewCtrl = new LoginCtrl(_loginView);
        if (_createRoleView != null)
        {
            CreateRoleViewCtrl = new CreateRoleCtrl(_createRoleView);
        }
    }

    //主城场景加载完成后，再来加载主城场景相关的ui控制器
    public void InitMainCtrl()
    {
        if (_mainView != null)
        {

            MainViewCtrl = new MainCtrl(_mainView);
            _mainView.show();

            _isMainCtrlInited = true; // 标记已初始化

            // 执行所有之前被延迟的UI事件注册
            while (_pendingUIEvents.Count > 0)
            {
                var action = _pendingUIEvents.Dequeue();
                action?.Invoke();
            }
        }
    }

    // 注册主城相关ui的按键事件
    public void RegistMainUIKeyEvent()
    {
        // 如果主控制器还未初始化，将注册逻辑加入队列等待
        if (!_isMainCtrlInited || MainViewCtrl == null || _mainView == null)
        {
            Debug.LogWarning("MainViewCtrl 未初始化，UI事件注册已延迟。将在初始化后执行。");
            _pendingUIEvents.Enqueue(() =>
            {
                // 这里是真正要执行的注册逻辑
                DoRegistMainUIKeyEvent();
            });
            return;
        }
        // 已初始化，直接执行
        DoRegistMainUIKeyEvent();
    }

    // 提取出的实际注册逻辑
    private void DoRegistMainUIKeyEvent()
    {
        if (PlayerInputCtrl.Instance == null)
        {
            Debug.LogError("PlayerInputCtrl.Instance 未初始化！");
            return;
        }

        PlayerInputCtrl.Instance.MainUIKeyEvent += (string key) =>
        {
            switch (key)
            {
                case "L":
                    MainViewCtrl.ShowMainWindow(windowType.SkillInfoWinodow);
                    break;
                case "B":
                    MainViewCtrl.ShowMainWindow(windowType.KnapsackWindow);
                    CameraMGR.Instance.knapsackWindowAngle(_mainView.GetWindow(windowType.KnapsackWindow));
                    break;
                case "C":
                    MainViewCtrl.ShowMainWindow(windowType.RoleAttributeWindow);
                    CameraMGR.Instance.RoleAttrWindowAngle(_mainView.GetWindow(windowType.RoleAttributeWindow));
                    break;
            }
        };
        Debug.Log("主城UI按键事件注册完成。");
    }


    //注册主城相关ui的按键事件
    //public void RegistMainUIKeyEvent()
    //{
    //    if (MainViewCtrl == null || _mainView == null)
    //    {
    //        Debug.LogError("MainViewCtrl 或 _mainView 未初始化，请先调用 InitMainCtrl()");
    //        return;
    //    }

    //    if (PlayerInputCtrl.Instance == null)
    //    {
    //        Debug.LogError("PlayerInputCtrl.Instance 未初始化！");
    //        return;
    //    }

    //    PlayerInputCtrl.Instance.MainUIKeyEvent += (string key) =>
    //    {
    //        switch (key)
    //        {
    //            case "L":
    //                MainViewCtrl.ShowMainWindow(windowType.SkillInfoWinodow);
    //                break;
    //            case "B":
    //                MainViewCtrl.ShowMainWindow(windowType.KnapsackWindow);
    //                CameraMGR.Instance.knapsackWindowAngle(_mainView.GetWindow(windowType.KnapsackWindow));
    //                break;
    //            case "C":
    //                MainViewCtrl.ShowMainWindow(windowType.RoleAttributeWindow);
    //                CameraMGR.Instance.RoleAttrWindowAngle(_mainView.GetWindow(windowType.RoleAttributeWindow));
    //                break;
    //        }
    //    };
    //}

    //屏幕坐标转化为ui坐标
    public Vector2 ScreenPointToViewPoint(Vector2 screenPos)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvs.transform as RectTransform, screenPos, _canvs.worldCamera, out pos);
        return pos;
    }


}
