using Google.Protobuf;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

/**
 * *登录界面
 * 
 */
public class LoginWindow : WindowBase
{
    //账号输入框
    [SerializeField, Header("账号输入")] private TMP_InputField _iptAcct;
    //密码输入框
    [SerializeField, Header("密码")] private TMP_InputField _iptPasd;
    //记住账号toggle
    [SerializeField, Header("记住账号toggle")] private Toggle _togRememberAcct;
    //协议
    [SerializeField, Header("记住协议toggle")] private Toggle _togAgreement;

    private void Awake()
    {
        //勾选协议
        int agreement = PlayerPrefs.GetInt("Agreement");
        if (agreement == 1)
        {
            _togAgreement.isOn = true;
        }

        //是否记住账号
        string acct = PlayerPrefs.GetString("PlayerAccount");
        if (!string.IsNullOrEmpty(acct))
        {
            _togRememberAcct.isOn = true;
            _iptAcct.text = acct;
        }
    }

    public void OnGotoRegistBtnClicked()
    {
        //t跳转注册界面
        UIRoot.Instance.LoginViewCtrl.ShowWindow(windowType.RegistWindow);

    }
    public void OnLoginBtnClicked()
    {
        //判断是否为空
        if (string.IsNullOrEmpty(_iptAcct.text))
        {
            Debug.Log("账号为空");
            TipsMgr.Instance.ShowSystemTips("账号不能为空");
            return;
        }

        if (string.IsNullOrEmpty(_iptPasd.text))
        {
            Debug.Log("密码为空");
            TipsMgr.Instance.ShowSystemTips("密码不能为空");
            return;
        }
        //是否勾选用户协议，有勾选则保存为本地

        if (!_togAgreement.isOn)
        {
            Debug.Log("没有同意用户协议");
            TipsMgr.Instance.ShowSystemTips("请阅读并勾选用户协议");
        }

        PlayerPrefs.SetInt("Agreement", 1);

        //勾选记住账号，有则保存在本地
        if (_togRememberAcct.isOn)
        {
            PlayerPrefs.SetString("PlayerAccount", _iptAcct.text);
        }
        else
        {
            PlayerPrefs.SetString("PlayerAccount", "");
        }

        PlayerPrefs.Save();
        //服务器验证，通过了才可以登录
        LoginReq req = new LoginReq()
        {
            UserName = _iptAcct.text,
            Password = _iptPasd.text,
        };

        NetSocketMgr.Client.SendData(NetDefine.CMD_LoginCode, req.ToByteString());
        ////服务器验证，通过才可以登录
        //Debug.Log("登录成功");
        //UIRoot.Instance.LoginViewCtrl.ShowWindow(windowType.GameServerWindow);
    }
}
