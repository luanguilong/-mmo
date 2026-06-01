param(
    [string]$Source = "D:\unity\My project (5)",
    [string]$Dest = "$PSScriptRoot\..\Client"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $Source)) {
    throw "Source not found: $Source"
}

$excludeDirs = @(
    "Library", "Temp", "Logs", "Obj", "Build", "Builds",
    "Bundles", "HybridCLRData", "build", "game", ".vs", ".git"
)

Write-Host "Source: $Source"
Write-Host "Dest:   $Dest"

New-Item -ItemType Directory -Force -Path $Dest | Out-Null

$robocopyArgs = @(
    $Source, $Dest,
    "/E", "/XD"
) + $excludeDirs + @(
    "/XF", "*.csproj", "*.sln", "*.user", "*.suo",
    "/NFL", "/NDL", "/NJH", "/NJS", "/nc", "/ns", "/np"
)

& robocopy @robocopyArgs
if ($LASTEXITCODE -ge 8) {
    throw "robocopy failed with exit code $LASTEXITCODE"
}

Write-Host "Copy done."
