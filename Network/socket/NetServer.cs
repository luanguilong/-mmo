using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


public class NetServer
{
    private Socket _socket;

    private Dictionary<int, IContainer> _cmdDic = new Dictionary<int, IContainer>();
    private NetClient _client;

    public NetServer(NetClient client)
    {
        this._client = client;
    }

    public void StartServer(string ip, int port)
    {
        //创建socket  //ipv4   //数据传输方式stream ，tcp协议
        _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        //设置ip和端口
        EndPoint endPoint = new IPEndPoint(IPAddress.Parse(ip), port);

        //绑定ip和端口
        _socket.Bind(endPoint);

        Console.WriteLine("服务器开启成功：" + endPoint.ToString());


        //设置Socket最大连接数
        _socket.Listen(100);

        //socket.Accept
        Thread listenThread = new Thread(ListenConnectSocket);
        listenThread.IsBackground = true;
        listenThread.Start();
    }

    //开始监听客户端连接
    private void ListenConnectSocket()
    {
        _socket.BeginAccept(ClientConnectCB, null);
    }


    //客户端连接，并处理连接后的逻辑
    private void ClientConnectCB(IAsyncResult ar)
    {
        try
        {
            Socket clientSocket = _socket.EndAccept(ar);

            LogMsg.Info($"客户端::{clientSocket.RemoteEndPoint}连接成功");

            //开始接收客户端数据
            Session session = new Session(_cmdDic, _client);

            // 生成SessionId
            int sessionId = SessionMgr.Instance.GetInstanceInter();

            // 设置SessionId
            session.SessionId = sessionId;

            // 添加到SessionMgr
            SessionMgr.Instance.AddSession(session, sessionId);

            LogMsg.Info($"新Unity客户端连接: SessionId={sessionId}, RemoteEndPoint={clientSocket.RemoteEndPoint}");

            session.ReceiveData(clientSocket);//每一个session代表每一个连接的客户端

            //当处理完成当前客户端连接后，继续处理下一个客户端的连接请求

            ListenConnectSocket();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void RegistCommand(int cmd, IContainer container)
    {
        _cmdDic.Add(cmd, container);
    }


}

