using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetErrorMGR : Singleton<NetErrorMGR>
{

    public void Init()
    {
        //注册错误相关消息
        SocketDispathcer.Instance.AddEventHandler(NetDefine.CMD_ErrCode, OnErrorMsgHandle);
    }
    //处理错误消息
    private void OnErrorMsgHandle(ByteString data)
    {
        ErrMsg errMsg = ErrMsg.Parser.ParseFrom(data);
        switch (errMsg.CmdCode)
        {
            case CmdCode.AcctExist:
                TipsMgr.Instance.ShowSystemTips("账号已存在");
                break;
            case CmdCode.ServerError:
                TipsMgr.Instance.ShowSystemTips("服务端生成错误");
                break;
            case CmdCode.AccNotExist:
                TipsMgr.Instance.ShowSystemTips("账号不存在");
                break;
            case CmdCode.PasswordError:
                TipsMgr.Instance.ShowSystemTips("密码错误");
                break;
            case CmdCode.AccDisable:
                TipsMgr.Instance.ShowSystemTips("账号禁用");
                break;
            case CmdCode.ReqParamError:
                TipsMgr.Instance.ShowSystemTips("请求参数错误");
                break;
            case CmdCode.NicknameExist:
                TipsMgr.Instance.ShowSystemTips("昵称已经存在");
                break;
            case CmdCode.UserNameIllegal:
                TipsMgr.Instance.ShowSystemTips("用户名不合法");
                break;
            case CmdCode.PhoneNumIllegal:
                TipsMgr.Instance.ShowSystemTips("手机号码不合法");
                break;
            case CmdCode.PasswordIllegal:
                TipsMgr.Instance.ShowSystemTips("密码不合法");
                break;
            case CmdCode.UserOftenLogin:
                TipsMgr.Instance.ShowSystemTips("频繁登录");
                break;
        }

    }
}
