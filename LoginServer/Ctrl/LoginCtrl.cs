using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


internal class LoginCtrl : IContainer
{

    //登录服务器作为客户端时候，收到中心服务器发来的处理结果的数据
    public void OnClientCommand(ServerBase serverBase, BasePackage basePackage)
    {
        Session session = SessionMgr.Instance.GetSession(basePackage.UnitySessionId);

        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_RegistCode:
                OnRegistResultHandle(session, basePackage);
                break;

            case NetDefine.CMD_LoginCode:
                OnLoginResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_GetServerListCode:
                OnGetServerListResultHandle(session, basePackage);
                break;
            case NetDefine.CMD_LoginGameServerCode:
                OnLoginGameServerResultHandle(session, basePackage);
                break;

        }
    }


    //登录游戏服务器返回数据
    private void OnLoginGameServerResultHandle(Session session, BasePackage basePackage)
    {
        LoginGameServerRet ret = LoginGameServerRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnLoginGameServerResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }


    //获取服务器列表数据返回
    private void OnGetServerListResultHandle(Session session, BasePackage basePackage)
    {
        GetServerListRet ret = GetServerListRet.Parser.ParseFrom(basePackage.Data);
        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnGetServerListResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //登录请求的结果返回
    private void OnLoginResultHandle(Session session, BasePackage basePackage)
    {
        LoginRet ret = LoginRet.Parser.ParseFrom(basePackage.Data);

        //todo
        // ret.CmdCode!=CmdCode.Succe  session.SendError()
        LogMsg.Info("OnLoginResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    //注册结果处理
    private void OnRegistResultHandle(Session session, BasePackage basePackage)
    {
        RegistRet ret = RegistRet.Parser.ParseFrom(basePackage.Data);
        LogMsg.Info("OnRegistResultHandle::" + ret.ToString());
        if (ret.CmdCode != CmdCode.Succe)
        {
            session.SendError(basePackage, ret.CmdCode);
            return;
        }
        //把结果数据返回unity端
        session.SendData(basePackage);
    }

    public void OnInit()
    {
        throw new NotImplementedException();
    }

    //登录服务器，作为服务端时候，收到服务端发来的数据
    public void OnServerCommand(ServerBase serverBase, BasePackage basePackage)
    {
        switch (basePackage.ProtoCode)
        {
            case NetDefine.CMD_RegistCode:
                OnRegistHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_LoginCode:
                OnLoginHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_GetServerListCode:
                OnGetServerListHandle(serverBase, basePackage);
                break;
            case NetDefine.CMD_LoginGameServerCode:
                OnLoginGameServerHandle(serverBase, basePackage);
                break;



        }
    }


    //请求登录服务器
    private void OnLoginGameServerHandle(ServerBase serverBase, BasePackage basePackage)
    {
        LoginGameServerReq req = LoginGameServerReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给中心服务器
        //todo 请求的用户和密码的合法性
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnLoginGameServerHandle::" + req.ToString());
    }

    //请求获取服务器列表
    private void OnGetServerListHandle(ServerBase serverBase, BasePackage basePackage)
    {

        GetServerListReq req = GetServerListReq.Parser.ParseFrom(basePackage.Data);
        //把收到的数据发送给中心服务器
        //todo 请求的用户和密码的合法性
        serverBase._client.SendData(basePackage);
        LogMsg.Info("OnGetServerListHandle::" + req.ToString());
    }


    //登录请求
    private void OnLoginHandle(ServerBase serverBase, BasePackage basePackage)
    {

        LoginReq req = LoginReq.Parser.ParseFrom(basePackage.Data);

        //把收到的数据发送给中心服务器

        //用户频繁登录
        long timer = DataUtils.Instance.GetLoginMilliseconds(req.UserName);
        if (timer > 0 && DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - timer < 300)
        {
            serverBase.SendError(basePackage, CmdCode.UserOftenLogin);
            return;
        }

        DataUtils.Instance.AddLoginMilliseconds(req.UserName, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());

        //todo 请求的用户和密码的合法性
        serverBase._client.SendData(basePackage);

        LogMsg.Info("OnRegistHandle::" + req.ToString());
    }


    //处理注册事件
    private void OnRegistHandle(ServerBase serverBase, BasePackage basePackage)
    {

        RegistReg req = RegistReg.Parser.ParseFrom(basePackage.Data);
        //todo 验证合法性
        //用户名合法性
        if (!DataUtils.IsValidUserName(req.UserName))
        {
            serverBase.SendError(basePackage, CmdCode.UserNameIllegal);
            return;
        }
        //手机号码合法性
        //if (DataUtils.IsValidMobile(req.PhoneNum))
        //{
        //    serverBase.SendError(basePackage, CmdCode.PhoneNumIllegal);
        //    return;
        //}

        if (req.Password.Length < 4 || req.Password.Length > 16)
        {
            serverBase.SendError(basePackage, CmdCode.PasswordIllegal);
            return;
        }


        //把收到的数据发送给中心服务器
        serverBase._client.SendData(basePackage);

        LogMsg.Info("OnRegistHandle::" + req.ToString());
    }
}

