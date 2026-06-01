param(
    [string]$RepoRoot = "$PSScriptRoot\.."
)

Set-Location $RepoRoot

$paths = @(
    ".gitignore",
    "README.md",
    "tools/copy-client.ps1",
    "tools/stage-client-code.ps1",
    "Client/.gitignore",
    "Client/Packages",
    "Client/ProjectSettings",
    "Client/Assets.meta",
    "Client/Assets/Boot.meta",
    "Client/Assets/Boot/Load.cs",
    "Client/Assets/Boot/Load.cs.meta",
    "Client/Assets/Boot/HotUPDateView.cs",
    "Client/Assets/Boot/HotUPDateView.cs.meta",
    "Client/Assets/Editor.meta",
    "Client/Assets/Editor/CollectRuntimeShaders.cs",
    "Client/Assets/Editor/CollectRuntimeShaders.cs.meta",
    "Client/Assets/Editor/HybridCLRBuildCacheHelper.cs",
    "Client/Assets/Editor/HybridCLRBuildCacheHelper.cs.meta",
    "Client/Assets/Editor/BuildAssetsCommand.cs",
    "Client/Assets/Editor/BuildAssetsCommand.cs.meta",
    "Client/Assets/HybridCLRGenerate",
    "Client/Assets/HybridCLRGenerate.meta",
    "Client/Assets/AssetBundleCollectorSetting.asset",
    "Client/Assets/AssetBundleCollectorSetting.asset.meta",
    "Client/Assets/AssetBundleBuilderSetting.asset",
    "Client/Assets/AssetBundleBuilderSetting.asset.meta",
    "Client/Assets/ShaderVariantCollectorSetting.asset",
    "Client/Assets/ShaderVariantCollectorSetting.asset.meta",
    "Client/Assets/GM_Game.meta",
    "Client/Assets/GM_Game/GM_Game.asmdef",
    "Client/Assets/GM_Game/GM_Game.asmdef.meta",
    "Client/Assets/GM_Game/scripts",
    "Client/Assets/GM_Game/Models/NPC/NpcCtrlforAri.cs",
    "Client/Assets/GM_Game/Models/NPC/NpcCtrlforAri.cs.meta",
    "Client/Assets/GM_Game/plugins/HighlightPlus/Scripts"
)

foreach ($p in $paths) {
    if (Test-Path $p) {
        git add $p
    } else {
        Write-Warning "Skip missing: $p"
    }
}

Write-Host "Staged client code only. Run: git status"
