param([switch]$SignedPayload)
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$cc="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory bin -Force | Out-Null
if (!$SignedPayload) { & $cc /nologo /target:winexe /platform:x64 /optimize+ /win32icon:assets\emma.ico /resource:assets\icon.png,icon.png /out:bin\EMMA-DiskHealth.exe /r:System.Management.dll src\Product.cs src\Features.cs src\V11.cs src\EmmaDisk.cs
if($LASTEXITCODE){throw "Application build failed"}
} else {
  $payload = "signed-app\EMMA-DiskHealth.exe"
  if ((Get-AuthenticodeSignature $payload).Status -ne "Valid") { throw "Invalid payload" }
  Copy-Item $payload bin\EMMA-DiskHealth.exe -Force
}
& $cc /nologo /target:winexe /platform:x64 /optimize+ /win32icon:assets\emma.ico /out:bin\EMMA-DiskHealth-Setup.exe /resource:bin\EMMA-DiskHealth.exe,Emma.exe src\Product.cs src\Setup11.cs
if($LASTEXITCODE){throw "Setup build failed"}
& $cc /nologo /out:bin\Check.exe /r:System.Management.dll src\EmmaDisk.cs tests\Check.cs
if($LASTEXITCODE){throw "Test build failed"}
& .\bin\Check.exe
if($LASTEXITCODE){throw "SMART check failed"}


foreach ($file in @("EMMA-DiskHealth.exe","EMMA-DiskHealth-Setup.exe")) {
  $meta=(Get-Item "bin\$file").VersionInfo
  if ($meta.ProductName -ne "EMMA DiskHealth" -or $meta.ProductVersion -ne "1.2.1.0") {throw "Invalid metadata: $file"}
}
$assembly=[Reflection.Assembly]::LoadFile((Resolve-Path bin\EMMA-DiskHealth-Setup.exe).Path)
$stream=$assembly.GetManifestResourceStream("Emma.exe")
try {
  $sha=[Security.Cryptography.SHA256]::Create()
  $hash=[BitConverter]::ToString($sha.ComputeHash($stream)).Replace("-","")
  if ($hash -ne (Get-FileHash bin\EMMA-DiskHealth.exe).Hash) {throw "Embedded application differs"}
} finally { $stream.Dispose(); $sha.Dispose() }
