$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$cc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory bin -Force | Out-Null
& $cc /nologo /target:winexe /platform:x64 /optimize+ /win32icon:assets\emma.ico /resource:assets\icon.png,icon.png /out:bin\EMMA-DiskHealth.exe /r:System.Management.dll src\Features.cs src\V11.cs src\EmmaDisk.cs
if($LASTEXITCODE){throw "Application build failed"}
& $cc /nologo /target:winexe /platform:x64 /optimize+ /win32icon:assets\emma.ico /out:bin\EMMA-DiskHealth-Setup.exe /resource:bin\EMMA-DiskHealth.exe,Emma.exe src\Setup11.cs
if($LASTEXITCODE){throw "Setup build failed"}
& $cc /nologo /out:bin\Check.exe /r:System.Management.dll src\EmmaDisk.cs tests\Check.cs
if($LASTEXITCODE){throw "Test build failed"}
& .\bin\Check.exe
if($LASTEXITCODE){throw "SMART check failed"}

