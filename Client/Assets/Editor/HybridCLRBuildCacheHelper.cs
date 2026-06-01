using System.IO;
using System.Linq;
using HybridCLR.Editor.Commands;
using UnityEditor;
using UnityEngine;

namespace HybridCLR.Editor
{
    /// <summary>
    /// Clears Unity incremental build cache when the Build Settings scene list changes.
    /// HybridCLR Generate/AOTDlls uses scripts-only builds and fails if PlayerDataCache is stale.
    /// </summary>
    public static class HybridCLRBuildCacheHelper
    {
        public static void ClearIncrementalBuildCache()
        {
            // 关闭“仅脚本/跳过数据构建”，避免与 HybridCLR 的 scripts-only 构建冲突
            EditorUserBuildSettings.buildScriptsOnly = false;

            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            string[] relativeDirs =
            {
                "Library/PlayerDataCache",
                "Library/BuildCache",
                "HybridCLRData/StrippedAOTDllsTempProj",
            };

            foreach (string relativeDir in relativeDirs)
            {
                string fullPath = Path.Combine(projectRoot, relativeDir);
                if (!Directory.Exists(fullPath))
                    continue;

                Directory.Delete(fullPath, true);
                Debug.Log($"[HybridCLR] Cleared: {relativeDir}");
            }

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path);
            Debug.Log($"[HybridCLR] Current Build Settings scenes:\n  " + string.Join("\n  ", scenes));
        }

        [MenuItem("HybridCLR/Tools/Clear Incremental Build Cache", priority = 103)]
        public static void ClearCacheMenu()
        {
            ClearIncrementalBuildCache();
        }

        [MenuItem("HybridCLR/Generate/AOTDlls (Clear Build Cache First)", priority = 104)]
        public static void GenerateStripedAOTDllsWithCleanCache()
        {
            ClearIncrementalBuildCache();
            StripAOTDllCommand.GenerateStripedAOTDlls();
        }

        [MenuItem("HybridCLR/Generate/All (Clear Build Cache First)", priority = 199)]
        public static void GenerateAllWithCleanCache()
        {
            ClearIncrementalBuildCache();
            PrebuildCommand.GenerateAll();
        }
    }
}
