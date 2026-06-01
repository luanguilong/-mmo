using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// 控制器基类
public class CtrlBase : IDisposable
{
    protected UIbase _View;
    public CtrlBase(UIbase View)
    {
        _View = View;

    }

    public virtual void ShowView(bool isShow = true)
    {
        _View.show(isShow);
    }
    // 显示窗口
    public virtual void ShowWindow(windowType windowType, object obj = null)
    {
        if (_View.gameObject.activeSelf)
        {
            _View.show();
        }
        _View.ShowWindow(windowType, obj);// 显示窗口
    }

    public virtual void RefreshWindow(windowType windowType, object obj = null)
    {
        _View.RefreshWindow(windowType, obj);
    }


    // 显示主城窗口
    public virtual void ShowMainWindow(windowType windowType, object obj = null)
    {
        if (_View.gameObject.activeSelf)
        {
            _View.show();
        }
        _View.ShowMainWindow(windowType, obj);// 显示窗口
    }

    /// <summary>仅显示死亡窗口，不影响其它 UI。</summary>
    public virtual void ShowDeadWindowOnly(object obj = null)
    {
        if (_View.gameObject.activeSelf)
        {
            _View.show();
        }
        _View.ShowDeadWindowOnly(obj);
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }


}
