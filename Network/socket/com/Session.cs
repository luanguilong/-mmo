using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


public class Session : ServerBase
{
    public int SessionId { get; set; }

    public int _roleId;
    public Session(Dictionary<int, IContainer> cmdDic, NetClient client)
    {
        _cmdDic = cmdDic;
        _client = client;
        SessionMgr.Instance.AddSession(this);
    }

    //开始监听客户端发来的数据
    public void ReceiveData(Socket socket)
    {
        _socket = socket;
        BeginReceive();
    }

    protected override void HandleCommand(BasePackage basePackage)
    {
        if (!_cmdDic.TryGetValue(basePackage.ProtoCode, out IContainer container) || container == null)
        {
            LogMsg.Info($"command not regist, protoCode={basePackage.ProtoCode}");
            return;
        }
        if (_client != null)
        {
            if (_client._clientType == ClientType.LoginServer || _client._clientType == ClientType.GateServer)
            {
                basePackage.UnitySessionId = SessionId;
            }
            if (_client._clientType == ClientType.GameServer)
            {
                basePackage.GateSessionId = SessionId;
            }
        }
        container.OnServerCommand(this, basePackage);
    }
    //protected override void HandleCommand(BasePackage basePackage)
    //{
    //    IContainer container = _cmdDic[basePackage.ProtoCode];
    //    if (container == null)
    //    {
    //        LogMsg.Info("command not regist");
    //        return;
    //    }

    //    if (_client != null)
    //    {
    //        if (_client._clientType == ClientType.LoginServer || _client._clientType == ClientType.GateServer)
    //        {
    //            basePackage.UnitySessionId = SessionId;
    //        }
    //        if (_client._clientType == ClientType.GameServer)
    //        {
    //            basePackage.GateSessionId = SessionId;
    //        }

    //    }

    //    container.OnServerCommand(this, basePackage);
    //}

    public override void Disconnect()
    {
        try
        {
            LogMsg.Info($"=== Session.Disconnect开始 ===");
            LogMsg.Info($"SessionId: {SessionId}");

            if (_socket != null)
            {
                LogMsg.Info($"RemoteEndPoint: {_socket.RemoteEndPoint}");
            }

            if (_client != null && _client._clientType == ClientType.GateServer)
            {
                // 发送退出游戏请求
                if (_roleId > 0 && _client.IsConnected)
                {
                    try
                    {
                        RoleExitGameReq req = new RoleExitGameReq() { RoleId = _roleId };
                        _client.SendData(NetDefine.CMD_RoleExitGameCode, req.ToByteString());
                    }
                    catch { } // 忽略发送异常
                }

                // 从SessionMgr移除
                SessionMgr.Instance?.RemoveSession(SessionId);
                LogMsg.Info($"从SessionMgr移除Session: {SessionId}");
            }

            base.Disconnect();
            LogMsg.Info($"=== Session.Disconnect结束 ===");
        }
        catch (Exception ex)
        {
            LogMsg.Info($"Session.Disconnect 异常: {ex.Message}");
        }


        //// 找到网关服务器，作为客户端时候
        // if (_client._clientType == ClientType.GateServer)
        // {
        //     RoleExitGameReq req = new RoleExitGameReq()
        //     {
        //        RoleId = _roleId
        //     };
        //     _client.SendData(NetDefine.CMD_RoleExitGameCode, req.ToByteString());

        //     //清除存储在sessionmgr对象中的sesion对象
        //     SessionMgr.Instance.RemoveSession(SessionId);
        // }
        // base.Disconnect();
    }
}
