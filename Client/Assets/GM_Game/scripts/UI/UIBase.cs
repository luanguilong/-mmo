using System;
using System.Collections.Generic;
using UnityEngine;
/**
 * Title:UI基类
 * Description:适用于所有UI的Base类
 */

public class UIbase : MonoBehaviour
{
    protected Dictionary<windowType, WindowBase> windowDic;


    private void EnsureActiveInHierarchy(GameObject go)
    {
        if (go == null) return;


        Transform t = go.transform.parent;
        while (t != null)
        {
            if (!t.gameObject.activeSelf)
            {
                Debug.LogWarning($"UIbase: {go.name} 的父物体处于未激活状态: {t.gameObject.name}");
                break;
            }
            t = t.parent;
        }


        List<GameObject> toEnable = new List<GameObject>();
        if (!go.activeSelf) toEnable.Add(go);
        t = go.transform.parent;
        while (t != null)
        {
            if (!t.gameObject.activeSelf) toEnable.Add(t.gameObject);
            t = t.parent;
        }

        for (int i = toEnable.Count - 1; i >= 0; i--)
        {
            toEnable[i].SetActive(true);
        }
    }
    public virtual void InitView()
    {
        windowDic = new Dictionary<windowType, WindowBase>();
    }
    public virtual void show(bool isShow = true)
    {
        gameObject.SetActive(isShow);
    }


    /// <summary>
    /// 根据WindowType返回Window
    /// </summary>
    /// <param name="windowType"></param>
    /// <returns></returns>
    public WindowBase GetWindow(windowType windowType)
    {
        return windowDic[windowType];
    }

    public virtual void RefreshWindow(windowType windowType, object obj)
    {
        windowDic[windowType].RefreshUI(obj);
    }


    /// <summary>
    /// 根据WindowType显示Window
    /// </summary>
    /// <param name="windowType"></param>
    public void ShowWindow(windowType windowType, object obj = null)
    {
        if (windowDic == null || windowDic.Count <= 0)
        {
            return;
        }

        if (windowType == windowType.DeadWindow)
        {
            if (!windowDic.ContainsKey(windowType) || windowDic[windowType] == null)
            {
                var foundDead = FindObjectOfType<DeadWindow>(true);
                if (foundDead != null)
                {
                    windowDic[windowType] = foundDead;
                    Debug.Log($"UIbase.ShowWindow: 自动找到 DeadWindow: {foundDead.name}");
                }
            }

            Debug.Log($"UIbase.ShowWindow(DeadWindow): windowDicCount={windowDic.Count}, hasKey={windowDic.ContainsKey(windowType)}, deadValNull={(windowDic.ContainsKey(windowType) ? windowDic[windowType] == null : true)}");

            if (windowDic.ContainsKey(windowType) && windowDic[windowType] != null)
            {
                var go = windowDic[windowType].gameObject;
                Debug.Log($"UIbase.ShowWindow(DeadWindow): activeSelf={go.activeSelf}, activeInHierarchy={go.activeInHierarchy}, goName={go.name}");
            }
        }

        foreach (var item in windowDic)
        {
            if (item.Value == null) { continue; }
            item.Value.show(item.Key == windowType, obj);

        }

        if (windowType == windowType.DeadWindow)
        {
            if (windowDic.ContainsKey(windowType) && windowDic[windowType] != null)
            {
                var go = windowDic[windowType].gameObject;

                EnsureActiveInHierarchy(go);
                Debug.Log($"UIbase.ShowWindow(DeadWindow): after activeSelf={go.activeSelf}, activeInHierarchy={go.activeInHierarchy}");
            }
            else
            {
                Debug.LogError("UIbase.ShowWindow(DeadWindow): windowDic 中未找到或未注册 DeadWindow，无法显示。");
            }
        }

    }
    // 根据指定的windowtype显示对应的window
    public void ShowMainWindow(windowType windowType, object obj = null)
    {
        if (windowDic == null || windowDic.Count <= 0)
        {
            return;
        }

        if (windowDic.ContainsKey(windowType))
        {
            // 防御性判断：windowDic 可能存在 key，但 value 未在 Inspector 绑定，避免空引用异常。
            if (windowDic[windowType] == null)
            {
                Debug.LogError($"UIbase.ShowMainWindow: windowType={windowType} 对应的 WindowBase 引用为空，请检查 MainView/Inspector 绑定。");
                return;
            }

            if (windowDic[windowType].gameObject.activeSelf)// 当前窗口已显示则隐藏
            {
                windowDic[windowType].show(false);
            }
            else
            {
                windowDic[windowType].show(true, obj);
                // 确保父层级激活，避免 activeSelf=true 但 activeInHierarchy=false 的情况
                EnsureActiveInHierarchy(windowDic[windowType].gameObject);
            }

        }
    }

    /// <summary>
    /// 专门用于显示死亡窗口的方法，确保即使其他方法失败时也能正确显示死亡窗口
    /// </summary>
    public void ShowDeadWindowOnly(object obj = null)
    {
        if (windowDic == null || windowDic.Count <= 0) return;

        const windowType wt = windowType.DeadWindow;
        if (!windowDic.ContainsKey(wt) || windowDic[wt] == null)
        {
            var found = FindObjectOfType<DeadWindow>(true);
            if (found != null) windowDic[wt] = found;
        }

        if (!windowDic.ContainsKey(wt) || windowDic[wt] == null)
        {
            Debug.LogWarning("UIbase.ShowDeadWindowOnly: 未找到 DeadWindow，请检查 MainView 或场景中是否存在 DeadWindow。");
            return;
        }

        var wb = windowDic[wt];
        wb.show(true, obj);
        EnsureActiveInHierarchy(wb.gameObject);
    }


}
