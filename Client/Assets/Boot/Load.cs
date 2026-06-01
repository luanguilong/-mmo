using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using YooAsset;
using HybridCLR;
using System.Reflection;
using static UnityEngine.Rendering.ReloadAttribute;

/**
 * Title:
 * Description:
 */


public class Load : MonoBehaviour
{

    [SerializeField, Header("运行模式")] private EPlayMode _playMode = EPlayMode.EditorSimulateMode;
    [SerializeField, Header("资源系统地址")] private string defaultHostServer;
    [SerializeField, Header("备用地址")] private string fallbackHostServer;
    [SerializeField, Header("热更新View")] private HotUPDateView _HotUPDateView;
    private ResourcePackage package;

    // 获取资源的数据
    private static Dictionary<string, byte[]> s_assetDatas = new Dictionary<string, byte[]>();

    // 补充元数据的 dll 列表，Yooasset 中不需要加后缀
    public static List<string> AOTMetaAssemblyNames { get; } = new List<string>()
    {
        "mscorlib.dll",
        "System.dll",
        "System.Core.dll",
        //"Assembly-CSharp.dll"
    };

    private void Awake()
    {
        // 初始化 YooAsset
        InitYooAsset();
    }

    /// <summary>
    /// 初始化 YooAsset
    /// </summary>
    private void InitYooAsset()
    {
        // 初始化
        YooAssets.Initialize();

        // 创建默认的资源包
        package = YooAssets.CreatePackage("DefaultPackage");

        // 设置该资源包为默认的资源包，后续使用 YooAssets 相关加载接口加载该资源包内容。
        YooAssets.SetDefaultPackage(package);

        StartCoroutine(InitPackage());
    }

    private IEnumerator InitPackage()
    {
        InitializationOperation operation = null;

        switch (_playMode)
        {
            case EPlayMode.EditorSimulateMode:
                // 编辑器模式
                EditorSimulateModeParameters editorParameters = new EditorSimulateModeParameters();
                editorParameters.SimulateManifestFilePath = EditorSimulateModeHelper.SimulateBuild("DefaultPackage");
                operation = package.InitializeAsync(editorParameters);
                break;

            case EPlayMode.HostPlayMode:
                // 联机运行模式
                HostPlayModeParameters hostParameters = new HostPlayModeParameters();
                hostParameters.BuildinQueryServices = new GameQueryServices();
                hostParameters.DeliveryQueryServices = new GameDeliveryQueryServices();
                hostParameters.DecryptionServices = new GameDecryptionServices();
                hostParameters.RemoteServices = new RemoteServices(defaultHostServer, fallbackHostServer);
                operation = package.InitializeAsync(hostParameters);
                break;
        }

        // 等待初始化完成
        yield return operation;

        Debug.Log("operation::" + operation.Status);
        if (operation.Status != EOperationStatus.Succeed)
        {
            Debug.Log($"{operation.Error}");
            yield break;
        }

        // 初始化完成后，获取最新版本信息
        var versionOperation = package.UpdatePackageVersionAsync();
        yield return versionOperation;
        if (versionOperation.Status != EOperationStatus.Succeed)
        {
            Debug.LogError("RequestVersion Error::" + versionOperation.Error);
            yield break;
        }

        // 更新资源清单
        var manifestOperation = package.UpdatePackageManifestAsync(versionOperation.PackageVersion);
        yield return manifestOperation;

        if (manifestOperation.Status != EOperationStatus.Succeed)
        {
            Debug.LogError("UpdateManifest Error::" + manifestOperation.Error);
            yield break;
        }

        yield return WarmUpShaderVariants();
        yield return Download();
    }

    /// <summary>
    /// 开始下载资源
    /// </summary>
    private IEnumerator Download()
    {
        int downloadingMaxNum = 10;
        int failedTryAgain = 3;
        var downloader = package.CreateResourceDownloader(downloadingMaxNum, failedTryAgain);

        // 没有需要下载的资源
        if (downloader.TotalDownloadCount == 0)
        {
            _HotUPDateView.RefreshUI(1, "没有资源需要下载");
            yield return InitCode();
            yield break;
        }

        int totalDownloadCount = downloader.TotalDownloadCount;
        long totalDownloadBytes = downloader.TotalDownloadBytes;

        downloader.OnDownloadOverCallback = OnDownloadOverCallback;
        downloader.OnDownloadErrorCallback = OnDownloadErrorCallback;
        downloader.OnDownloadProgressCallback = OnDownloadProgressCallback;
        downloader.OnStartDownloadFileCallback = OnStartDownloadFileCallback;

        downloader.BeginDownload();
        yield return downloader;

        if (downloader.Status == EOperationStatus.Succeed)
        {
            yield return InitCode();
        }
        else
        {
            Debug.Log("下载失败...");
            yield break;
        }
    }

    /// <summary>
    /// 开始加载补充元数据 dll
    /// </summary>
    private IEnumerator InitCode()
    {
        var assets = new List<string> {
               "GM_Game.dll"
        }.Concat(AOTMetaAssemblyNames);

        foreach (var asset in assets)
        {
            var dllHandle = package.LoadAssetAsync<TextAsset>("Assets/GM_Game/Dlls/" + asset);
            yield return dllHandle;
            TextAsset textAsset = dllHandle.AssetObject as TextAsset;
            s_assetDatas[asset] = textAsset.bytes;
            Debug.Log($"dll:{asset} size:{textAsset.bytes.Length}");
        }

        LoadMetadataForAOTAssemblies();

#if !UNITY_EDITOR
        Assembly.Load(s_assetDatas["GM_Game.dll"]);
#endif

        yield return EnterGame();
    }

    IEnumerator WarmUpShaderVariants()
    {
        var svcHandle = package.LoadAssetAsync<ShaderVariantCollection>("Assets/GM_Game/Shaders/MyShaderVariants.shadervariants");
        yield return svcHandle;
        if (svcHandle.Status == EOperationStatus.Succeed && svcHandle.AssetObject is ShaderVariantCollection svc)
        {
            svc.WarmUp();
            Debug.Log($"[Load] ShaderVariantCollection WarmUp, shaderCount={svc.shaderCount}");
        }
        else
        {
            Debug.LogWarning($"[Load] ShaderVariantCollection load failed: {svcHandle.LastError}");
        }
    }

    IEnumerator EnterGame()
    {
        SceneOperationHandle handle = package.LoadSceneAsync("Assets/GM_Game/Scenes/Scene_login");
        yield return handle;
        Debug.Log("加载场景完成");
    }

    private void OnStartDownloadFileCallback(string fileName, long sizeBytes)
    {
        Debug.Log($"开始下载：{fileName}  大小：{sizeBytes / 1024f}KB");
    }

    private void OnDownloadProgressCallback(int totalDownloadCount, int currentDownloadCount,
        long totalDownloadBytes, long currentDownloadBytes)
    {
        float prgs = currentDownloadBytes * 1.0f / totalDownloadBytes;

        _HotUPDateView.RefreshUI(prgs, $"下载进度::{currentDownloadBytes / 1024 / 1024}M/{totalDownloadBytes / 1024 / 1024}M【{prgs * 100:F0}%】");

        Debug.Log($"文件总数:: {totalDownloadCount} 已下载文件数::{currentDownloadCount} 总大小::{totalDownloadBytes / 1024.0f / 1024} M " +
           $"  已下载大小::{currentDownloadBytes / 1024}KB");
    }

    private void OnDownloadErrorCallback(string fileName, string error)
    {
        Debug.Log($"下载失败::{fileName}  Error::{error}");
    }

    private void OnDownloadOverCallback(bool isSucceed)
    {
        Debug.Log("下载" + (isSucceed ? " 成功 " : "失败") + " ....");
    }

    private static void LoadMetadataForAOTAssemblies()
    {
        // 注意，这里元数据是给 AOT dll 补元数据，不是给热更新 dll 补元数据。
        HomologousImageMode mode = HomologousImageMode.SuperSet;
        foreach (var aotDllName in AOTMetaAssemblyNames)
        {
            byte[] dllBytes = s_assetDatas[aotDllName];
            LoadImageErrorCode err = RuntimeApi.LoadMetadataForAOTAssembly(dllBytes, mode);
            Debug.Log($"LoadMetadataForAOTAssembly:{aotDllName}. mode:{mode} ret:{err}");
        }
    }
}

internal class GameDecryptionServices : IDecryptionServices
{
    public ulong LoadFromFileOffset(DecryptFileInfo fileInfo)
    {
        return 32;
    }

    public byte[] LoadFromMemory(DecryptFileInfo fileInfo)
    {
        throw new NotImplementedException();
    }

    public Stream LoadFromStream(DecryptFileInfo fileInfo)
    {
        return new FileStream(fileInfo.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read); ;
    }

    public uint GetManagedReadBufferSize()
    {
        return 1024;
    }
}

internal class RemoteServices : IRemoteServices
{
    private readonly string _defaultHostServer;
    private readonly string _fallbackHostServer;

    public RemoteServices(string defaultHostServer, string fallbackHostServer)
    {
        _defaultHostServer = defaultHostServer;
        _fallbackHostServer = fallbackHostServer;
    }

    public string GetRemoteFallbackURL(string fileName)
    {
        return $"{_fallbackHostServer}/{fileName}";
    }

    public string GetRemoteMainURL(string fileName)
    {
        return $"{_defaultHostServer}/{fileName}";
    }
}

internal class GameDeliveryQueryServices : IDeliveryQueryServices
{
    public DeliveryFileInfo GetDeliveryFileInfo(string packageName, string fileName)
    {
        throw new NotImplementedException();
    }

    public bool QueryDeliveryFiles(string packageName, string fileName)
    {
        return false;
    }
}

internal class GameQueryServices : IBuildinQueryServices
{
    public bool QueryStreamingAssets(string packageName, string fileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "yoo", packageName, fileName);
        return File.Exists(filePath);
    }
}
