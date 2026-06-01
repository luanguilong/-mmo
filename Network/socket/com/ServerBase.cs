using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


public class ServerBase
{

    //客户端类型
    public ClientType _clientType;

    public Action<int, ByteString> OnReceiveMSG;

    //指令集
    protected Dictionary<int, IContainer> _cmdDic = new Dictionary<int, IContainer>();
    //缓冲区
    private byte[] _buffer = new byte[1024 * 4];

    protected Socket _socket;

    //连接状态
    protected ConnState _connState;

    //作为服务端时，需要拿到客户端引用
    public NetClient _client;


    //开始接收服务端发来的数据
    protected void BeginReceive()
    {
        _socket.BeginReceive(_buffer, 0, _buffer.Length, SocketFlags.None, OnReceiveCB, null);
    }

    // 添加这个属性
    public bool IsConnected
    {
        get
        {
            return _socket != null && _socket.Connected;
        }
    }

    //处理服务端发来的数据
    private void OnReceiveCB(IAsyncResult ar)
    {
        try
        {
            //返回的字节数
            int len = _socket.EndReceive(ar);
            if (len > 0)//开始处理 
            {
                while (true)
                {
                    ushort msglen = BitConverter.ToUInt16(_buffer, 0);//ToUInt16无符号16位整数，范围为0到65535
                    if (len >= msglen + 2) //消息体加消息头，ushort+2
                    {
                        //解析后的最终数据
                        byte[] data = NetUtils.Instance.ParseData(_buffer, msglen);
                        if (data != null)
                        {
                            BasePackage basePackage = BasePackage.Parser.ParseFrom(data);
                            Console.WriteLine("basePackage:" + basePackage.ToString());
                            HandleCommand(basePackage);

                        }
                        //tcp粘包，发送方和接受方读写速度不一致，多个数据包被合并成一个数据包
                        len -= (msglen + 2);//当前总包长，减去第一个包的长度
                        if (len > 0) //说明粘包
                        {
                            Buffer.BlockCopy(_buffer, msglen + 2, _buffer, 0, len);
                        }


                    }
                    else
                    {
                        break;
                    }


                }

                BeginReceive();
            }
            else
            {
                Disconnect();
            }
        }
        catch (Exception ex)
        {
            Disconnect();
            LogMsg.Info(ex.Message);
        }
    }

    protected virtual void HandleCommand(BasePackage basePackage)
    {

    }

    public virtual void Disconnect()
    {
        _connState = ConnState.Disconnected;

        if (_socket != null)
        {
            _socket.Close();
            _socket = null;
        }
    }


    public void SendData(BasePackage basePackage, int protoCode = -1, ByteString data = null)//发送数据
    {
        try
        {
            // 添加这个检查！
            if (basePackage == null)
            {
                LogMsg.Info("SendData Error: basePackage is null!");
                return;
            }
            // 第2行：检查socket
            if (_socket == null)
            {
                LogMsg.Info("SendData: _socket is null!");
                return;
            }
            // 第3行：检查连接状态
            if (!_socket.Connected)
            {
                LogMsg.Info($"SendData: Socket未连接，RemoteEndPoint={_socket.RemoteEndPoint}");
                return;
            }

            if (protoCode != -1)
            {
                basePackage.ProtoCode = protoCode;
            }

            if (data != null)
            {
                basePackage.Data = data;
            }
            LogMsg.Info($"{_socket.RemoteEndPoint}发送了数据::{basePackage.ToString()}");
            // 第5行：发送数据
            byte[] sendBytes = NetUtils.Instance.MakeData(basePackage.ToByteArray());
            if (sendBytes != null && sendBytes.Length > 0)
            {
                _socket.Send(sendBytes);
            }

            // _socket.Send(NetUtils.Instance.MakeData(basePackage.ToByteArray()));
        }
        catch (Exception ex)
        {
            LogMsg.Info($"SendData异常: {ex.Message}\nStackTrace: {ex.StackTrace}");
            // 发生异常时断开连接
            Disconnect();
        }
    }

    public void SendData(int protoCode = -1, ByteString data = null)
    {
        BasePackage basePackage = new BasePackage();
        SendData(basePackage, protoCode, data);
    }
    public void SendData(int unitySessionId, int protoCode = -1, ByteString data = null)
    {
        BasePackage basePackage = new BasePackage();
        basePackage.UnitySessionId = unitySessionId;
        SendData(basePackage, protoCode, data);
    }

    public void SendError(BasePackage basePackage, CmdCode cmdCode)
    {
        ErrMsg errMsg = new ErrMsg()
        {
            CmdCode = cmdCode,
        };
        SendData(basePackage, NetDefine.CMD_ErrCode, errMsg.ToByteString());
    }
}

