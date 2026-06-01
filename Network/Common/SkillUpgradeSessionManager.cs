using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// 技能升级会话管理器
public class SkillUpgradeSessionManager
{
    private static SkillUpgradeSessionManager _instance;
    public static SkillUpgradeSessionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new SkillUpgradeSessionManager();
            }
            return _instance;
        }
    }

    private Dictionary<string, object> _sessionStore = new Dictionary<string, object>();
    private Dictionary<string, Action<UpgradeSkillRet>> _callbacks = new Dictionary<string, Action<UpgradeSkillRet>>();

    public void AddSession(string key, object sessionInfo)
    {
        lock (_sessionStore)
        {
            if (!_sessionStore.ContainsKey(key))
            {
                _sessionStore[key] = sessionInfo;
            }
        }
    }

    public object GetSession(string key)
    {
        lock (_sessionStore)
        {
            if (_sessionStore.ContainsKey(key))
            {
                return _sessionStore[key];
            }

            // 尝试通配符匹配
            if (key.Contains("*"))
            {
                string pattern = key.Replace("*", ".*");
                var regex = new System.Text.RegularExpressions.Regex(pattern);

                foreach (var k in _sessionStore.Keys)
                {
                    if (regex.IsMatch(k))
                    {
                        return _sessionStore[k];
                    }
                }
            }

            return null;
        }
    }

    public void RemoveSession(string key)
    {
        lock (_sessionStore)
        {
            if (_sessionStore.ContainsKey(key))
            {
                _sessionStore.Remove(key);
            }
        }

        lock (_callbacks)
        {
            if (_callbacks.ContainsKey(key))
            {
                _callbacks.Remove(key);
            }
        }
    }

    public void AddCallback(string key, Action<UpgradeSkillRet> callback)
    {
        lock (_callbacks)
        {
            if (!_callbacks.ContainsKey(key))
            {
                _callbacks[key] = callback;
            }
        }
    }

    public void InvokeCallback(string key, UpgradeSkillRet ret)
    {
        Action<UpgradeSkillRet> callback = null;

        lock (_callbacks)
        {
            if (_callbacks.ContainsKey(key))
            {
                callback = _callbacks[key];
            }
            else
            {
                // 尝试通配符匹配
                if (key.Contains("*"))
                {
                    string pattern = key.Replace("*", ".*");
                    var regex = new System.Text.RegularExpressions.Regex(pattern);

                    foreach (var k in _callbacks.Keys)
                    {
                        if (regex.IsMatch(k))
                        {
                            callback = _callbacks[k];
                            break;
                        }
                    }
                }
            }
        }

        callback?.Invoke(ret);
    }
}