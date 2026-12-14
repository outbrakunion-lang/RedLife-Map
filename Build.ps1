param([string]$GameRoot = $env:REDLIFE_GAME_ROOT)
$ErrorActionPreference = 'Stop'
if (-not $GameRoot) { throw 'Pass -GameRoot or set REDLIFE_GAME_ROOT.' }
if (-not (Test-Path -LiteralPath $GameRoot -PathType Container)) { throw "Game folder not found: $GameRoot" }
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'dotnet SDK is required.' }
$GameRoot = (Resolve-Path -LiteralPath $GameRoot).Path
$refs = @('BepInEx/core/BepInEx.Core.dll','BepInEx/core/BepInEx.Unity.IL2CPP.dll','BepInEx/core/Il2CppInterop.Runtime.dll','BepInEx/interop/Il2Cppmscorlib.dll','BepInEx/interop/UnityEngine.CoreModule.dll','BepInEx/interop/UnityEngine.IMGUIModule.dll','BepInEx/interop/UnityEngine.ImageConversionModule.dll','BepInEx/interop/UnityEngine.InputLegacyModule.dll','BepInEx/interop/UnityEngine.TerrainModule.dll','BepInEx/interop/UnityEngine.UIModule.dll','BepInEx/interop/UnityEngine.UI.dll','BepInEx/interop/UnityEngine.TextRenderingModule.dll')
foreach ($ref in $refs) { if (-not (Test-Path -LiteralPath (Join-Path $GameRoot $ref) -PathType Leaf)) { throw "Missing build reference: $ref. Run the game with BepInEx once." } }
& dotnet build (Join-Path $PSScriptRoot 'src/RedLifeMap.csproj') -c Release "-p:GameRoot=$GameRoot" --nologo
if ($LASTEXITCODE -ne 0) { throw 'RedLifeMap build failed.' }
$out = Join-Path $PSScriptRoot ('artifacts/' + (Get-Date -Format 'yyyyMMdd-HHmmssfff'))
$plugins = Join-Path $out 'package/BepInEx/plugins'
New-Item -ItemType Directory -Force -Path $plugins | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'src/bin/Release/net6.0/RedLifeMap.dll') -Destination $plugins
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'src/RedLifeMap.png') -Destination $plugins
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'docs/INSTALL.md') -Destination (Join-Path $out 'package/INSTALL.md')
$zip = Join-Path $out 'RedLifeMap-0.4.0.zip'
Compress-Archive -Path (Join-Path $out 'package/*') -DestinationPath $zip
"$((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash)  RedLifeMap-0.4.0.zip" | Set-Content -LiteralPath (Join-Path $out 'SHA256SUMS.txt')
Write-Host "Built: $zip"
