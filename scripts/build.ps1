param(
    [string]$RuffleVersion = "v0.8.0",
    [string]$OutputDir = ""
)

$ErrorActionPreference = "Stop"

$RootDir = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $RootDir "dist"
}

$RuffleDir = Join-Path $RootDir "tools\ruffle"
$RuffleExe = Join-Path $RuffleDir "ruffle.exe"

if (-not (Test-Path $RuffleExe)) {
    Write-Host "Downloading Ruffle $RuffleVersion..."
    New-Item -ItemType Directory -Force -Path $RuffleDir | Out-Null
    $ZipPath = Join-Path $RootDir "tools\ruffle.zip"
    $Url = "https://github.com/ruffle-rs/ruffle/releases/download/$RuffleVersion/ruffle-$($RuffleVersion.TrimStart('v'))-windows-x86_64.zip"
    Invoke-WebRequest -Uri $Url -OutFile $ZipPath
    Expand-Archive -Path $ZipPath -DestinationPath $RuffleDir -Force
    Remove-Item $ZipPath
}

Write-Host "Building standalone Taki.exe..."
$ProjPath = Join-Path $RootDir "src\TakiLauncher\TakiLauncher.csproj"
dotnet publish $ProjPath -c Release -r win-x64 -o $OutputDir --nologo

$BuiltExe = Join-Path $OutputDir "Taki.exe"
if (-not (Test-Path $BuiltExe)) {
    throw "Build succeeded but $BuiltExe was not found."
}

$SizeMB = [Math]::Round((Get-Item $BuiltExe).Length / 1MB, 2)
Write-Host "Done! Built $BuiltExe ($SizeMB MB)"
