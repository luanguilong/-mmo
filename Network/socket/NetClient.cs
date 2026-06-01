using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


public class NetClient : ServerBase
{
    private string _host;
    private int _port;


    private Timer _reconnectTimer;
    //是否需要重连
    public bool _isNeedReconn = true;

    //连接服务端成功回调
    public Action OnConnSucceed;

    //连接服务端失败回调
    public Action OnConnFailed;

    // 新增：重连次数计数器
    private int _reconnectAttempts = 0;
    private const int MAX_RECONNECT_ATTEMPTS = 3;

    public NetClient(string ip, int port, ClientType clientType)
    {
        _host = ip;
        _port = port;
        _clientType = clientType;
        _connState = ConnState.Disconnected;
    }

    //开始连接服务端
    public void StartConnect()
    {
        try
        {
            if (_connState != ConnState.Disconnected) { return; }
            {
                if (_socket == null)
                {
                    _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                }
            }
            //开始连接服务端
            _socket.BeginConnect(_host, _port, OnConnectCB, null);
        }
        catch (Exception ex)
        {
            Disconnect();
            Console.WriteLine(ex.Message);
        }
    }


    //连接服务端成功
    private void OnConnectCB(IAsyncResult ar)
    {
        try
        {
            _socket.EndConnect(ar);

            _connState = ConnState.Connected;

            OnConnSucceed?.Invoke();
            LogMsg.Info($"连接服务端成功:{_socket.RemoteEndPoint}");
            //开始接收服务端发来的数据
            BeginReceive();

            // 新增：连接成功时停止重连定时器
            StopReconnectTimer();

        }
        catch (Exception ex)
        {
            Disconnect();
            Console.WriteLine(ex.Message);
        }
    }


    //注册指令
    public void RegistCommand(int cmd, IContainer container)
    {
        _cmdDic.Add(cmd, container);
    }

    protected override void HandleCommand(BasePackage basePackage)
    {
        if (_clientType == ClientType.Unity)
        {
            OnReceiveMSG?.Invoke(basePackage.ProtoCode, basePackage.Data);
            return;
        }

        if (!_cmdDic.TryGetValue(basePackage.ProtoCode, out IContainer container) || container == null)
        {
            LogMsg.Info($"command not regist, protoCode={basePackage.ProtoCode}");
            return;
        }

        container.OnClientCommand(this, basePackage);
    }


    public override void Disconnect()//断开连接
    {
        OnConnFailed?.Invoke();
        //SetReconnectTimer();
        // 修改：只在需要重连且当前是已连接状态时设置重连定时器
        if (_isNeedReconn && _connState == ConnState.Connected)
        {
            SetReconnectTimer();
        }
        base.Disconnect();
    }
    //设置重连时间
    private void SetReconnectTimer()
    {
        if (!_isNeedReconn) return;

        _reconnectAttempts++;
        if (_reconnectAttempts > MAX_RECONNECT_ATTEMPTS)
        {
            Console.WriteLine("超过最大重连次数，停止重连");
            StopReconnectTimer();
            return;
        }

        if (_reconnectTimer == null)
        {
            _reconnectTimer = new Timer(ReConn);
        }

        // 修改：只执行一次，不重复
        int delay = Math.Min(3000 * _reconnectAttempts, 10000);
        _reconnectTimer.Change(delay, Timeout.Infinite);

        Console.WriteLine($"将在 {delay}ms 后尝试第 {_reconnectAttempts} 次重连");

        //if (_reconnectTimer == null)
        //{
        //    _reconnectTimer = new Timer(ReConn);
        //}
        //_reconnectTimer.Change(3000, 10000);
    }

    //断开重连
    private void ReConn(object state)
    {
        if (_isNeedReconn)
        {
            StartConnect();
        }
    }

    // 新增：停止重连定时器
    private void StopReconnectTimer()
    {
        if (_reconnectTimer != null)
        {
            _reconnectTimer.Change(Timeout.Infinite, Timeout.Infinite);
        }
        _reconnectAttempts = 0;
    }
}

