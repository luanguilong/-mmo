using Google.Protobuf;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public delegate void OnActionHandler(ByteString data);
public class SocketDispathcer : Singleton<SocketDispathcer>
{
    private Dictionary<int, OnActionHandler> _actionDic = new Dictionary<int, OnActionHandler>();


    //注册事件
    public void AddEventHandler(int protoCode, OnActionHandler handler)
    {
        Debug.Log($"SocketDispathcer添加事件处理: 协议码={protoCode}");
        if (!_actionDic.ContainsKey(protoCode))
        {
            _actionDic.Add(protoCode, handler);
        }
        else
        {
            Debug.LogWarning($"协议码 {protoCode} 已存在事件处理器，将被覆盖");
            _actionDic[protoCode] = handler; // 允许覆盖
        }
    }

    //删除事件
    public void RemoveEventHandler(int protoCode)
    {
        Debug.Log($"SocketDispathcer移除事件处理: 协议码={protoCode}");
        if (_actionDic.ContainsKey(protoCode))
        {
            _actionDic.Remove(protoCode);
        }
    }

    //派发事件
    public void DispatcherEvent(int protoCode, ByteString data)
    {
        Debug.Log($"SocketDispathcer分发消息: 协议码={protoCode}, 数据长度={data?.Length}");

        // 添加特定协议的处理日志
        if (protoCode == NetDefine.CMD_UpgradeSkillRetCode)
        {
            Debug.Log($"收到技能升级响应!");
        }

        if (_actionDic.ContainsKey(protoCode))
        {
            _actionDic[protoCode]?.Invoke(data);
        }
        else
        {
            Debug.LogWarning($"没有注册的消息处理器: 协议码={protoCode}");
        }
    }
}
