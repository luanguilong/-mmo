using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using YooAsset;

public class SceneMGR : Singleton<SceneMGR>
{
    //角色所在场景
    public SceneType _scneType;

    private LoadingView _loadingView;

    private IDisposable _dis;
    public void Init(LoadingView loadingView)
    {
        _loadingView = loadingView;
    }

    public void LoadScene(SceneType sceneType, Action callback)
    {
        _scneType = sceneType;

        //异步加载
        SceneOperationHandle handle = Global.Instance.YooPackage.LoadSceneAsync($"{ConstDefine.ScenePath}{sceneType.ToString()}");

        if (handle != null && _loadingView != null)
        {
            //当前ui设置在最前端
            _loadingView.transform.SetAsLastSibling();
            _loadingView.show();

            //s设置加载进度ui
            _dis = Observable.EveryUpdate().Subscribe(_ =>
             {
                 _loadingView.RefreshUI(handle.Progress, $"加载场景中:{(int)(handle.Progress * 100)}%");

                 //场景加载完成后
                 if (handle.Progress >= 1)
                 {
                     callback?.Invoke();
                     _loadingView.show(false);
                     _dis.Dispose();
                 }
             });
        }
    }
}
