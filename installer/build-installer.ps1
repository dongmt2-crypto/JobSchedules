<#
.SYNOPSIS
    Builds a portable ZIP and an Inno Setup installer for Job Schedules Interface.

.DESCRIPTION
    Steps:
      1. Reads the version from AssemblyInfo.vb (AssemblyInformationalVersion).
      2. Builds JobSchedulesInterface.sln in Release mode with MSBuild.
      3. Assembles artifacts\publish with the app, Resources\ (database, Images,
         JobsEngine.exe) and the generated .exe.config.
      4. Creates a portable ZIP in artifacts\dist.
      5. Compiles installer\JobSchedules.iss with Inno Setup into artifacts\dist.
      6. Writes update.json and SHA256SUMS.txt for the produced packages.

.PARAMETER IsccPath
    Full path to ISCC.exe. If omitted the script searches PATH and the usual
    Inno Setup 6/7 install locations.

.PARAMETER UpdateBaseUrl
    Base URL where the release assets will be hosted; used to write update.json.
    Defaults to the GitHub Releases download path for dongmt2-crypto/JobSchedules.

.PARAMETER UpdateNotes
    Release notes embedded in update.json and shown to users in the update prompt.

.PARAMETER SkipInstaller
    Only build the portable ZIP (no Inno Setup needed).

.PARAMETER SkipPortable
    Do not build the portable ZIP.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File installer\build-installer.ps1 `
        -UpdateNotes "Thêm menu Update, cài đặt và bản portable."
#>
[CmdletBinding()]
param(
    [ValidateSet('Release', 'Debug')]
    [string]$Configuration = 'Release',

    [string]$IsccPath,

    [string]$UpdateBaseUrl,

    [string]$UpdateNotes = "",

    [switch]$SkipInstaller,
    [switch]$SkipPortable
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir
$solutionFile = Join-Path $repoRoot 'JobSchedulesInterface.sln'
$assemblyInfoFile = Join-Path $repoRoot 'AssemblyInfo.vb'
$resourcesDir = Join-Path $repoRoot 'Resources'
$issFile = Join-Path $scriptDir 'JobSchedules.iss'

foreach ($required in @($solutionFile, $assemblyInfoFile, $resourcesDir)) {
    if (-not (Test-Path -LiteralPath $required)) {
        throw "Required path not found: $required"
    }
}
if (-not $SkipInstaller -and -not (Test-Path -LiteralPath $issFile)) {
    throw "Inno Setup script not found: $issFile"
}

# --- Version ---------------------------------------------------------------
$assemblyInfo = Get-Content -LiteralPath $assemblyInfoFile -Raw
$versionMatch = [regex]::Match($assemblyInfo, '<Assembly:\s*AssemblyInformationalVersion\("([^"]+)"\)>')
if (-not $versionMatch.Success) {
    throw "Could not find AssemblyInformationalVersion in $assemblyInfoFile."
}
$Version = $versionMatch.Groups[1].Value.Trim()

$numericMatch = [regex]::Match($Version, '^(\d+)\.(\d+)\.(\d+)(?:\.(\d+))?')
if (-not $numericMatch.Success) {
    throw "Version '$Version' is not numeric (expected something like 2.0.0)."
}
$versionParts = @(
    $numericMatch.Groups[1].Value,
    $numericMatch.Groups[2].Value,
    $numericMatch.Groups[3].Value,
    $(if ($numericMatch.Groups[4].Success) { $numericMatch.Groups[4].Value } else { '0' })
)
$versionQuad = $versionParts -join '.'

Write-Host "Job Schedules build" -ForegroundColor Cyan
Write-Host "  Configuration : $Configuration"
Write-Host "  Version       : $Version ($versionQuad)"
Write-Host "  Repo root     : $repoRoot"

# --- Paths -----------------------------------------------------------------
$artifactsDir = Join-Path $repoRoot 'artifacts'
$buildDir = Join-Path $artifactsDir 'build'
$publishDir = Join-Path $artifactsDir 'publish'
$distDir = Join-Path $artifactsDir 'dist'

foreach ($dir in @($buildDir, $publishDir, $distDir)) {
    if (Test-Path -LiteralPath $dir) {
        Remove-Item -LiteralPath $dir -Recurse -Force
    }
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
}

# --- Build -----------------------------------------------------------------
function Find-MSBuild {
    $frameworkMsbuild = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\MSBuild.exe'
    if (Test-Path -LiteralPath $frameworkMsbuild) {
        return $frameworkMsbuild
    }
    $cmd = Get-Command 'MSBuild.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($cmd) {
        return $cmd.Source
    }
    throw "MSBuild.exe was not found. Install .NET Framework 4.x or Visual Studio Build Tools."
}

Write-Host "`n[1/5] Building solution..." -ForegroundColor Cyan
$msbuild = Find-MSBuild
Write-Host "  Using MSBuild: $msbuild"
$outArg = '/p:OutDir=' + $buildDir + '\'
& $msbuild $solutionFile "/p:Configuration=$Configuration" $outArg '/t:Rebuild' '/nologo' '/v:m'
if ($LASTEXITCODE -ne 0) {
    throw "MSBuild failed with exit code $LASTEXITCODE"
}

$builtExe = Join-Path $buildDir 'JobSchedulesInterface.exe'
if (-not (Test-Path -LiteralPath $builtExe)) {
    throw "Build output not found: $builtExe"
}

# --- Assemble publish folder ----------------------------------------------
Write-Host "`n[2/5] Assembling publish folder..." -ForegroundColor Cyan
Copy-Item -LiteralPath $builtExe -Destination $publishDir -Force
$builtConfig = Join-Path $buildDir 'JobSchedulesInterface.exe.config'
if (Test-Path -LiteralPath $builtConfig) {
    Copy-Item -LiteralPath $builtConfig -Destination $publishDir -Force
} else {
    Copy-Item -LiteralPath (Join-Path $repoRoot 'app.config') -Destination (Join-Path $publishDir 'JobSchedulesInterface.exe.config') -Force
}
Copy-Item -Path (Join-Path $resourcesDir '*') -Destination $publishDir -Recurse -Force

$requiredFiles = @(
    'JobSchedulesInterface.exe',
    'JobSchedulesInterface.exe.config',
    'JobsEngine.exe',
    'database\message.xml',
    'database\data.xml',
    'Images\new.bmp'
)
$missing = @()
foreach ($relative in $requiredFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $publishDir $relative))) {
        $missing += $relative
    }
}
if ($missing.Count -gt 0) {
    throw "Publish output is incomplete; missing: $($missing -join ', ')"
}

$fileVersion = [System.Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $publishDir 'JobSchedulesInterface.exe'))
Write-Host ("  Product version: {0}" -f $fileVersion.ProductVersion)
if ($fileVersion.ProductVersion -and ($fileVersion.ProductVersion -notmatch [regex]::Escape($Version))) {
    Write-Host ("  Warning: file ProductVersion '{0}' does not match AssemblyInformationalVersion '{1}'." -f $fileVersion.ProductVersion, $Version) -ForegroundColor Yellow
}

# --- Portable ZIP ----------------------------------------------------------
$zipName = "JobSchedules-$Version-portable.zip"
$zipPath = Join-Path $distDir $zipName
if ($SkipPortable) {
    Write-Host "`n[3/5] Portable ZIP skipped (-SkipPortable)." -ForegroundColor Yellow
} else {
    Write-Host "`n[3/5] Creating portable ZIP: $zipName" -ForegroundColor Cyan
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [System.IO.Compression.ZipFile]::CreateFromDirectory(
        $publishDir,
        $zipPath,
        [System.IO.Compression.CompressionLevel]::Optimal,
        $false)
}

# --- Installer -------------------------------------------------------------
function Find-Iscc {
    param([string]$ExplicitPath)

    if ($ExplicitPath) {
        if (-not (Test-Path -LiteralPath $ExplicitPath)) {
            throw "ISCC.exe not found at -IsccPath '$ExplicitPath'."
        }
        return (Resolve-Path -LiteralPath $ExplicitPath).Path
    }

    $command = Get-Command 'ISCC.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($command) {
        return $command.Source
    }

    $roots = @($env:ProgramFiles, ${env:ProgramFiles(x86)}, (Join-Path $env:LOCALAPPDATA 'Programs'))
    foreach ($root in $roots) {
        if (-not $root) { continue }
        foreach ($edition in @('Inno Setup 7', 'Inno Setup 6')) {
            $candidate = Join-Path $root "$edition\ISCC.exe"
            if (Test-Path -LiteralPath $candidate) {
                return $candidate
            }
        }
    }
    return $null
}

$setupPath = $null
if ($SkipInstaller) {
    Write-Host "`n[4/5] Installer skipped (-SkipInstaller)." -ForegroundColor Yellow
} else {
    Write-Host "`n[4/5] Compiling installer..." -ForegroundColor Cyan
    $iscc = Find-Iscc -ExplicitPath $IsccPath
    if (-not $iscc) {
        throw @"
ISCC.exe (Inno Setup) was not found.
Install Inno Setup 6.5+:
  winget install JRSoftware.InnoSetup
or download it from https://jrsoftware.org/isdl.php
Then re-run this script, or pass -IsccPath "C:\Path\To\ISCC.exe", or use -SkipInstaller.
"@
    }
    Write-Host "  Using ISCC: $iscc"

    $isccArgs = @(
        ('/DMyAppVersion=' + $Version),
        ('/DMyVersionQuad=' + $versionQuad),
        ('/DMySourceDir=' + $publishDir),
        ('/DMyOutputDir=' + $distDir),
        $issFile
    )
    & $iscc @isccArgs
    if ($LASTEXITCODE -ne 0) {
        throw "ISCC failed with exit code $LASTEXITCODE"
    }

    $setupName = "JobSchedules-Setup-$Version.exe"
    $setupPath = Join-Path $distDir $setupName
    if (-not (Test-Path -LiteralPath $setupPath)) {
        throw "Installer was not produced at $setupPath"
    }
}

# --- Update manifest + checksums -------------------------------------------
Write-Host "`n[5/5] Writing update.json and SHA256SUMS.txt..." -ForegroundColor Cyan
$packages = @()
if (-not $SkipInstaller -and $setupPath) { $packages += $setupPath }
if (-not $SkipPortable -and (Test-Path -LiteralPath $zipPath)) { $packages += $zipPath }

$hashes = @{}
foreach ($file in $packages) {
    $hashes[$file] = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant()
}

$updateJsonPath = $null
if (-not $SkipInstaller -and $setupPath) {
    if (-not $UpdateBaseUrl) {
        $UpdateBaseUrl = "https://github.com/dongmt2-crypto/JobSchedules/releases/download/v$Version"
    }
    $baseUrl = $UpdateBaseUrl.TrimEnd('/')
    $manifest = [ordered]@{
        version  = $Version
        url      = $baseUrl + '/' + (Split-Path -Leaf $setupPath)
        sha256   = $hashes[$setupPath]
        size     = (Get-Item -LiteralPath $setupPath).Length
        notes    = $UpdateNotes
    }
    if (-not $SkipPortable -and (Test-Path -LiteralPath $zipPath)) {
        $manifest['portableUrl'] = $baseUrl + '/' + (Split-Path -Leaf $zipPath)
        $manifest['portableSha256'] = $hashes[$zipPath]
        $manifest['portableSize'] = (Get-Item -LiteralPath $zipPath).Length
    }
    $updateJsonPath = Join-Path $distDir 'update.json'
    $json = $manifest | ConvertTo-Json
    [System.IO.File]::WriteAllText($updateJsonPath, $json, (New-Object System.Text.UTF8Encoding($false)))
    $hashes[$updateJsonPath] = (Get-FileHash -LiteralPath $updateJsonPath -Algorithm SHA256).Hash.ToLowerInvariant()
}

$checksumLines = @()
foreach ($file in @($packages + @($updateJsonPath))) {
    if ($file) {
        $checksumLines += "$($hashes[$file])  $(Split-Path -Leaf $file)"
    }
}
$checksumPath = Join-Path $distDir 'SHA256SUMS.txt'
Set-Content -LiteralPath $checksumPath -Value $checksumLines -Encoding ASCII

Write-Host "`nBuild complete. Artifacts in $distDir" -ForegroundColor Green
foreach ($file in @($packages + @($updateJsonPath))) {
    if ($file) {
        $sizeMb = [math]::Round((Get-Item -LiteralPath $file).Length / 1MB, 2)
        Write-Host ("  {0}  ({1} MB)" -f (Split-Path -Leaf $file), $sizeMb)
    }
}
Write-Host "  SHA256SUMS.txt"
