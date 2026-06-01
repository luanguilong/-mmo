using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
//网络模块的管理类


public class NetSocketMgr : Singleton<NetSocketMgr>
{
    private static NetClient _client;

    public static NetClient Client { get => _client; }

    private SynchronizationContext synchronizationContext;

    public void Init()
    {
        synchronizationContext = SynchronizationContext.Current;

        ConnectServer(NetDefine.IPHost, NetDefine.LoginServerPort);

        NetErrorMGR.Instance.Init();

    }

    //开始连接服务端
    public void ConnectServer(string host, int prot, Action connSucceed = null, Action connFailed = null)
    {
        Disconnect();

        _client = new NetClient(host, prot, ClientType.Unity);
        _client.OnReceiveMSG += OnReceiveMsgHandle;
        if (connSucceed != null)
        {
            _client.OnConnSucceed = connSucceed;
        }
        if (connFailed != null)
        {
            _client.OnConnFailed = connFailed;
        }

        _client.StartConnect();
    }


    //收到服务端发来的数组
    private void OnReceiveMsgHandle(int protoCode, ByteString data)
    {
        Debug.Log($"NetSocketMgr收到消息: 协议码={protoCode}, 数据长度={data?.Length}");


        //子线程切换回主线程
        synchronizationContext.Post(_ =>
        {
            Debug.Log($"切换到主线程，准备派发消息: 协议码={protoCode}");

            if (SocketDispathcer.Instance != null)
            {
                SocketDispathcer.Instance.DispatcherEvent(protoCode, data);
            }
            else
            {
                Debug.LogError("SocketDispathcer.Instance 为空，无法派发消息");
            }
        }, null);

    }

    public void Disconnect()
    {
        if (_client != null)
        {
            _client._isNeedReconn = false;
            _client.Disconnect();
            _client = null;
        }
    }

}
