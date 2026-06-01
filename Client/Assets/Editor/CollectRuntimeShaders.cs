using System.IO;
using YooAsset.Editor;

/// <summary>
/// 只收集运行时需要的 Shader 资源，排除 ShaderGraph / SubGraph 等编辑器专用文件。
/// </summary>
[DisplayName("收集运行时Shader(.shader)")]
public class CollectRuntimeShaders : IFilterRule
{
    private static readonly string[] CollectExtensions = { ".shader", ".shadervariants" };

    public bool IsCollectAsset(FilterRuleData data)
    {
        var ext = Path.GetExtension(data.AssetPath);
        if (string.IsNullOrEmpty(ext))
            return false;

        ext = ext.ToLowerInvariant();
        if (ext == ".shadergraph" || ext == ".shadersubgraph" || ext == ".cginc" || ext == ".hlsl" || ext == ".cs")
            return false;

        for (int i = 0; i < CollectExtensions.Length; i++)
        {
            if (ext == CollectExtensions[i])
                return true;
        }

        return false;
    }
}
