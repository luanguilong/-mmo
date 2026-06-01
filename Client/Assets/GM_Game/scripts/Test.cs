using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

public class Test : MonoBehaviour
{
    private ResourcePackage package;
    private void Awake()
    {

        //初始化YooAsset
        InitYooAsset();
    }

    /// <summary>
    /// 初始化YooAsset
    /// </summary>
    private void InitYooAsset()
    {

        //初始化
        YooAssets.Initialize();

        // 创建默认的资源包
        package = YooAssets.CreatePackage("DefaultPackage");

        // 设置该资源包为默认的资源包，可以使用YooAssets相关加载接口加载该资源包内容。
        YooAssets.SetDefaultPackage(package);

        StartCoroutine(InitPackage());
    }


    private IEnumerator InitPackage()
    {//编辑器模式
        EditorSimulateModeParameters editorParameters = new EditorSimulateModeParameters();
        editorParameters.SimulateManifestFilePath = EditorSimulateModeHelper.SimulateBuild("DefaultPackage");
        InitializationOperation operation = package.InitializeAsync(editorParameters);
        yield return operation;

        gameObject.AddComponent<Global>();
        UIRoot.Instance.InitMainCtrl();

        yield break;
    }
}
