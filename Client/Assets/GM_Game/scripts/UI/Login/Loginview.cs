using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/**登录视图
 * 登录模块所有window的视图
 */
public class Loginview : UIbase
{
    [SerializeField, Header("登录窗口")] private LoginWindow _loginWindow;
    [SerializeField, Header("注册窗口")] private Regist_window _RegistWindow;
    [SerializeField, Header("服务器窗口")] private GameServerWindow _gameServerWindow;
    [SerializeField, Header("服务器列表串口")] private ServerListWindow _ServerListWindow;



    public override void InitView()
    {
        base.InitView();

        windowDic.Add(windowType.LoginWindow, _loginWindow);
        windowDic.Add(windowType.RegistWindow, _RegistWindow);
        windowDic.Add(windowType.GameServerWindow, _gameServerWindow);
        windowDic.Add(windowType.ServerListWindow, _ServerListWindow);
    }
    public void RegistGameServerBtnClicked(Action<GameServer> action)
    {
        _gameServerWindow.GameServerBtnClickAction = action;
    }

}
