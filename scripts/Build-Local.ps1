param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug",
    [string]$MySqlServer = "localhost",
    [int]$MySqlPort = 3306,
    [string]$MySqlDatabase = "dbseekergatewayschool"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$sln = Join-Path $repoRoot "SeekerGateway.sln"
$nugetPath = Join-Path $repoRoot ".tools\nuget.exe"

Write-Host "Junction LMS local setup / build check" -ForegroundColor Cyan
Write-Host "Repository: $repoRoot"

if (-not (Test-Path $sln)) { throw "SeekerGateway.sln not found. Run this script from the repository checkout." }

# Classic ASP.NET Framework WebApplication projects need Visual Studio MSBuild targets.
$msbuild = Get-Command msbuild.exe -ErrorAction SilentlyContinue
$msbuildPath = $null
if ($msbuild) {
    $msbuildPath = $msbuild.Source
} else {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} "Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        $found = & $vswhere -latest -products '*' -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
        if ($found) { $msbuildPath = $found }
    }
}
if (-not $msbuildPath) {
    Write-Host "MSBuild was not found." -ForegroundColor Yellow
    Write-Host "Install Visual Studio Build Tools with .NET desktop build tools and ASP.NET/web build tools."
    Write-Host "The .NET SDK alone cannot build this classic ASP.NET Framework solution."
    exit 2
}

# Keep NuGet CLI local to this checkout; no global install needed.
if (-not (Test-Path $nugetPath)) {
    New-Item -ItemType Directory -Force -Path (Split-Path $nugetPath) | Out-Null
    Write-Host "Downloading NuGet CLI..."
    Invoke-WebRequest -Uri "https://dist.nuget.org/win-x86-commandline/latest/nuget.exe" -OutFile $nugetPath
}

Write-Host "Restoring NuGet packages..."
& $nugetPath restore $sln
if ($LASTEXITCODE -ne 0) { throw "NuGet restore failed with exit code $LASTEXITCODE." }

Write-Host "Building solution with $msbuildPath ..."
& $msbuildPath $sln /m "/p:Configuration=$Configuration" '/p:Platform=Any CPU' /verbosity:minimal
if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE." }

Write-Host "Build succeeded." -ForegroundColor Green
Write-Host "This script does not install/configure MySQL, import schema/data, or launch IIS Express."
Write-Host ("Next create database '{0}' on {1}:{2}, then review database/mysql/01-create-schema.sql before applying it." -f $MySqlDatabase, $MySqlServer, $MySqlPort)
