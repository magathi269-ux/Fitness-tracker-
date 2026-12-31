$ErrorActionPreference = "Stop"
if (!$env:UNITY_EDITOR) { throw "Set UNITY_EDITOR to the Unity.exe path" }
Set-Location $PSScriptRoot
& $env:UNITY_EDITOR -batchmode -nographics -quit -projectPath $PSScriptRoot -buildTarget Android -executeMethod BuildAndroid.Build -logFile "$PSScriptRoot\android-build.log"
if ($LASTEXITCODE -ne 0 -or !(Test-Path Builds\BetterMe.apk)) {throw "Build failed; see android-build.log"}
Write-Host "APK: $PSScriptRoot\Builds\BetterMe.apk"
