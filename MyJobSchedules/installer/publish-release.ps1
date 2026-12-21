<#
.SYNOPSIS
    Publishes a Job Schedules Interface release to GitHub Releases.

.DESCRIPTION
    Steps:
      1. Builds the installer, portable ZIP and update.json (unless -SkipBuild).
      2. Copies artifacts\dist\update.json to the repository root so raw GitHub
         serves the latest manifest to the in-app updater.
      3. Commits and pushes update.json (unless -SkipCommit).
      4. Creates the GitHub release (tag v<version>) and uploads the setup .exe,
         portable ZIP, update.json and SHA256SUMS.txt.

    The GitHub token is read from GITHUB_TOKEN / GH_TOKEN, or from the stored
    Git credential for github.com.

.PARAMETER Notes
    Release notes embedded in update.json (passed to build-installer.ps1) and
    used as the GitHub release body unless -ReleaseBody is given.

.PARAMETER SkipBuild
    Use the packages already present in artifacts\dist.

.PARAMETER SkipCommit
    Do not commit/push update.json (useful for a dry run or manual commit).

.PARAMETER Draft
    Create the GitHub release as a draft.

.PARAMETER Prerelease
    Mark the GitHub release as a prerelease.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File installer\publish-release.ps1 `
        -Notes "Thêm menu Update; hỗ trợ cập nhật bản cài và bản portable."
#>
[CmdletBinding()]
param(
    [string]$Notes = "",

    [string]$ReleaseBody,

    [string]$Repository = 'dongmt2-crypto/JobSchedules',

    [string]$Branch = 'main',

    [string]$IsccPath,

    [switch]$SkipBuild,
    [switch]$SkipCommit,
    [switch]$Draft,
    [switch]$Prerelease
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir
$distDir = Join-Path $repoRoot 'artifacts\dist'
$manifestPath = Join-Path $distDir 'update.json'
$rootManifestPath = Join-Path $repoRoot 'update.json'

function Invoke-Git {
    param([string[]]$Arguments)
    $output = & git -C $repoRoot @Arguments 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "git $($Arguments -join ' ') failed: $($output -join [Environment]::NewLine)"
    }
    return $output
}

function Get-GitHubToken {
    foreach ($name in @('GITHUB_TOKEN', 'GH_TOKEN')) {
        $value = [Environment]::GetEnvironmentVariable($name)
        if ($value) { return $value.Trim() }
    }

    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = 'git'
    $psi.Arguments = 'credential fill'
    $psi.RedirectStandardInput = $true
    $psi.RedirectStandardOutput = $true
    $psi.UseShellExecute = $false
    $psi.CreateNoWindow = $true
    $process = [System.Diagnostics.Process]::Start($psi)
    $process.StandardInput.Write("protocol=https`nhost=github.com`n`n")
    $process.StandardInput.Close()
    $output = $process.StandardOutput.ReadToEnd()
    $process.WaitForExit()
    $line = ($output -split "`n" | Where-Object { $_ -match '^password=' } | Select-Object -First 1)
    if (-not $line) {
        throw "No GitHub token found. Set GITHUB_TOKEN or sign in with Git Credential Manager."
    }
    return ($line -replace '^password=', '').Trim()
}

# --- Build -----------------------------------------------------------------
if (-not $SkipBuild) {
    $buildScript = Join-Path $scriptDir 'build-installer.ps1'
    $buildArgs = @{ UpdateNotes = $Notes }
    if ($IsccPath) { $buildArgs['IsccPath'] = $IsccPath }
    & $buildScript @buildArgs
    if ($LASTEXITCODE -ne 0) {
        throw "build-installer.ps1 failed with exit code $LASTEXITCODE"
    }
}

if (-not (Test-Path -LiteralPath $manifestPath)) {
    throw "Update manifest not found: $manifestPath. Run build-installer.ps1 first."
}
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
$Version = [string]$manifest.version
if (-not $Version) {
    throw "Update manifest has no version."
}

$setupName = "JobSchedules-Setup-$Version.exe"
$zipName = "JobSchedules-$Version-portable.zip"
$setupPath = Join-Path $distDir $setupName
$zipPath = Join-Path $distDir $zipName
$checksumPath = Join-Path $distDir 'SHA256SUMS.txt'

foreach ($file in @($manifestPath, $setupPath, $zipPath, $checksumPath)) {
    if (-not (Test-Path -LiteralPath $file)) {
        throw "Required release file not found: $file"
    }
}

Write-Host "Publishing Job Schedules v$Version to $Repository" -ForegroundColor Cyan

# --- Commit update.json to the default branch ------------------------------
Copy-Item -LiteralPath $manifestPath -Destination $rootManifestPath -Force
if ($SkipCommit) {
    Write-Host "  update.json copied to repo root (-SkipCommit: not committed)." -ForegroundColor Yellow
} else {
    Invoke-Git @('add', '--', 'update.json') | Out-Null
    & git -C $repoRoot diff --cached --quiet -- update.json
    if ($LASTEXITCODE -ne 0) {
        Invoke-Git @('commit', '-m', "Release v$Version", '--', 'update.json') | Out-Null
        Invoke-Git @('push', 'origin', "HEAD:$Branch") | Out-Null
        Write-Host "  Committed and pushed update.json." -ForegroundColor Green
    } else {
        Write-Host "  update.json is already up to date in git."
    }
}

$headCommit = (Invoke-Git @('rev-parse', 'HEAD') | Select-Object -First 1).ToString().Trim()
$token = Get-GitHubToken
$headers = @{
    Authorization          = "Bearer $token"
    Accept                 = 'application/vnd.github+json'
    'User-Agent'           = 'JobSchedules-Release'
    'X-GitHub-Api-Version' = '2022-11-28'
}

# --- Create release --------------------------------------------------------
$tag = "v$Version"
$apiBase = "https://api.github.com/repos/$Repository"
$existing = $null
try {
    $existing = Invoke-RestMethod -Uri "$apiBase/releases/tags/$tag" -Headers $headers -Method Get
} catch {
    $existing = $null
}
if ($existing) {
    throw "Release $tag already exists: $($existing.html_url). Delete it on GitHub first or bump the version."
}

if (-not $ReleaseBody) {
    $ReleaseBody = $Notes
}
if (-not $ReleaseBody) {
    $ReleaseBody = "Job Schedules v$Version"
}

$bodyJson = [ordered]@{
    tag_name         = $tag
    target_commitish = $headCommit
    name             = "Job Schedules v$Version"
    body             = $ReleaseBody
    draft            = [bool]$Draft
    prerelease       = [bool]$Prerelease
} | ConvertTo-Json -Depth 4

$release = Invoke-RestMethod -Uri "$apiBase/releases" -Method Post -Headers $headers `
    -Body ([System.Text.Encoding]::UTF8.GetBytes($bodyJson)) -ContentType 'application/json; charset=utf-8'

Write-Host "  Created release $tag (id $($release.id))."

# --- Upload assets ---------------------------------------------------------
$uploadTemplate = [string]$release.upload_url
$uploadBase = $uploadTemplate -replace '\{\?name,label\}$', ''

$assets = @(
    @{ Path = $setupPath; Name = $setupName; ContentType = 'application/octet-stream' },
    @{ Path = $zipPath; Name = $zipName; ContentType = 'application/zip' },
    @{ Path = $manifestPath; Name = 'update.json'; ContentType = 'application/json' },
    @{ Path = $checksumPath; Name = 'SHA256SUMS.txt'; ContentType = 'text/plain' }
)

foreach ($asset in $assets) {
    $uploadUrl = $uploadBase + '?name=' + [Uri]::EscapeDataString($asset.Name)
    $uploadHeaders = @{
        Authorization  = "Bearer $token"
        Accept         = 'application/vnd.github+json'
        'User-Agent'   = 'JobSchedules-Release'
    }
    $result = Invoke-RestMethod -Uri $uploadUrl -Method Post -Headers $uploadHeaders `
        -ContentType $asset.ContentType -InFile $asset.Path
    Write-Host ("  Uploaded {0} ({1} bytes)" -f $asset.Name, $result.size) -ForegroundColor Green
}

Write-Host "`nRelease published: $($release.html_url)" -ForegroundColor Green
