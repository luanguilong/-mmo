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
        IContainer container = _cmdDic[basePackage.ProtoCode];
        if (container == null)
        {
            LogMsg.Info("command not regist");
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

    public override void Disconnect()
    {
        LogMsg.Info("Disconnect::" + _socket.RemoteEndPoint + "断开了连接");

        //找到网关服务器，作为客户端时候
        if (_client._clientType == ClientType.GateServer)
        {
            RoleExitGameReq req = new RoleExitGameReq()
            {
                RoleId = _roleId
            };
            _client.SendData(NetDefine.CMD_RoleExitGameCode, req.ToByteString());
        }
        base.Disconnect();
    }
}
