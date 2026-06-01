using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


public class SessionMgr : Singleton<SessionMgr>
{
    private int _instanceInter;
    private Dictionary<int, Session> _sessionDic = new Dictionary<int, Session>();

    public void AddSession(Session session, int sessionId = -1)//添加
    {
        if (sessionId <= 0)
        {
            sessionId = GetInstanceInter();
        }

        if (!_sessionDic.ContainsKey(sessionId))
        {
            session.SessionId = sessionId;
            _sessionDic.Add(sessionId, session);
        }
    }

    public void RemoveSession(int sessionId)//删除
    {
        if (_sessionDic.ContainsKey(sessionId))
        {
            _sessionDic.Remove(sessionId);
        }
    }

    public Session GetSession(int sessionId)//根据id获取session
    {
        if (_sessionDic.ContainsKey(sessionId))
        {
            return _sessionDic[sessionId];
        }

        return null;

        //if (_sessionDic.ContainsKey(sessionId))
        //{
        //    return _sessionDic[sessionId];
        //}
        //return null;
    }

    public int GetSessionCount()//返回的所有的连接session
    {
        return _sessionDic.Count;
    }
    public int GetInstanceInter()
    {
        return Interlocked.Increment(ref _instanceInter);
    }


}
