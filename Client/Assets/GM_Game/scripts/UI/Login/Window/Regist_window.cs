using TMPro;
using UnityEngine;
using System.Text.RegularExpressions;
using Google.Protobuf;
/**注册窗口
 * 
 */
public class Regist_window : WindowBase
{
    [SerializeField, Header("账号输入框")] private TMP_InputField _iptAcct;
    [SerializeField, Header("手机号码输入框")] private TMP_InputField _iptMobile;
    [SerializeField, Header("验证码输入框")] private TMP_InputField _iptVerify;
    [SerializeField, Header("密码输入框")] private TMP_InputField _iptPasd;
    [SerializeField, Header("确认密码输入框")] private TMP_InputField _iptSurePasd;

    public void onRegistBtnClicked()
    {
        //判断输入框是否空
        if (string.IsNullOrEmpty(_iptAcct.text))
        {
            Debug.Log("账号为空");
            TipsMgr.Instance.ShowSystemTips("账号不能为空");
            return;
        }

        if (_iptAcct.text.Length < 4 || _iptAcct.text.Length > 16)
        {
            Debug.Log("账号长度必须在4-16位之间");
            TipsMgr.Instance.ShowSystemTips("账号长度要在4-16位之间");
            return;
        }


        if (string.IsNullOrEmpty(_iptMobile.text))
        {
            Debug.Log("手机号为空");
            TipsMgr.Instance.ShowSystemTips("手机号为空");
            return;
        }

        // 验证手机号码（格式校验）

        if (!Regex.IsMatch(_iptMobile.text, @"^1[3-9]\d{9}$"))
        {
            Debug.Log("请输入正确的手机号码格式");
            TipsMgr.Instance.ShowSystemTips("请输入正确的手机号码格式");
            return;
        }


        if (string.IsNullOrEmpty(_iptVerify.text))
        {
            Debug.Log("验证码为空");
            TipsMgr.Instance.ShowSystemTips("验证码为空");
            return;
        }

        // 验证验证码（固定长度）
        if (_iptVerify.text.Length != 6)
        {
            Debug.Log("验证码必须为6位数字");
            TipsMgr.Instance.ShowSystemTips("验证码必须为六位数字");
            return;

        }
        if (!Regex.IsMatch(_iptVerify.text, @"^\d{6}$"))
        {
            Debug.Log("验证码只能包含数字");
            TipsMgr.Instance.ShowSystemTips("验证码只能包含数字");
            return;

        }

        if (string.IsNullOrEmpty(_iptPasd.text))
        {
            Debug.Log("密码为空");
            TipsMgr.Instance.ShowSystemTips("密码为空");
            return;
        }

        // 4. 验证密码（ 复杂度）
        if (_iptPasd.text.Length < 6 || _iptPasd.text.Length > 20)
        {
            Debug.Log("密码长度必须在6-20位之间");
            TipsMgr.Instance.ShowSystemTips("密码长度必须在6-20位之间");
            return;

        }
        if (!Regex.IsMatch(_iptPasd.text, @"^(?=.*[A-Za-z])(?=.*\d).+$"))
        {
            Debug.Log("密码必须包含字母和数字");
            TipsMgr.Instance.ShowSystemTips("密码必须包含字母和数字");
            return;
        }

        if (string.IsNullOrEmpty(_iptSurePasd.text))
        {
            Debug.Log("确认密码为空");
            TipsMgr.Instance.ShowSystemTips("确认密码为空");
            return;
        }
        //确认密码和密码是否一致
        if (!_iptSurePasd.text.Equals(_iptPasd.text))
        {
            Debug.Log("密码不一致！");
            TipsMgr.Instance.ShowSystemTips("密码不一致");
            return;
        }
        //Debug.Log("注册成功");

        //show(false);

        RegistReg req = new RegistReg()
        {
            UserName = _iptAcct.text,
            PhoneNum = _iptMobile.text,
            Password = _iptPasd.text,
        };

        NetSocketMgr.Client.SendData(NetDefine.CMD_RegistCode, req.ToByteString());
    }

    public void OnVerifyCodeBtnClicked()
    {
        Debug.Log("获取验证码成功");
        TipsMgr.Instance.ShowSystemTips("获取验证码成功");
    }

    //返回登录界面
    public void OnBackbtnClick()
    {
        UIRoot.Instance.LoginViewCtrl.ShowWindow(windowType.LoginWindow);
    }
}

