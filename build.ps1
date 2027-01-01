param(
    [string]$SptRoot = "C:\SPT 5.0"
)

$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectFile = Join-Path $ProjectRoot 'LMSP.csproj'
$NuGetConfig = Join-Path $ProjectRoot 'nuget.config'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK is not installed or dotnet is not on PATH. Install the .NET 10 SDK first.'
}

$SdkList = dotnet --list-sdks
if ($LASTEXITCODE -ne 0 -or -not ($SdkList -match '(^|\s)10\.')) {
    throw 'The .NET 10 SDK is required to build LMSP for SPT 5.0.'
}

if (-not (Test-Path -LiteralPath $SptRoot -PathType Container)) {
    throw "SPT folder was not found: $SptRoot`nPass the correct folder with -SptRoot."
}

$PluginRoot = Join-Path $SptRoot 'BepInEx\plugins'
if (-not (Test-Path -LiteralPath $PluginRoot -PathType Container)) {
    throw "BepInEx plugin folder was not found: $PluginRoot`nMake sure this is an installed SPT 5.0.x client folder."
}

Push-Location $ProjectRoot
try {
    Write-Host 'Restoring SPT 5 client dependencies...' -ForegroundColor Cyan
    dotnet restore $ProjectFile --configfile $NuGetConfig --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        throw "NuGet restore failed (exit code $LASTEXITCODE)."
    }

    Write-Host 'Building LMSP...' -ForegroundColor Cyan
    dotnet build $ProjectFile -c Release --no-restore
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed (exit code $LASTEXITCODE)."
    }

    $OutputRoot = Join-Path $ProjectRoot 'bin\Release\net10.0'
    $Dll = Join-Path $OutputRoot 'LMSP.dll'
    $Pdb = Join-Path $OutputRoot 'LMSP.pdb'
    if (-not (Test-Path -LiteralPath $Dll -PathType Leaf)) {
        throw "Build output was not created: $Dll"
    }

    $InstallFolder = Join-Path $PluginRoot 'LMSP'
    New-Item -ItemType Directory -Path $InstallFolder -Force | Out-Null
    Copy-Item -LiteralPath $Dll -Destination $InstallFolder -Force
    if (Test-Path -LiteralPath $Pdb -PathType Leaf) {
        Copy-Item -LiteralPath $Pdb -Destination $InstallFolder -Force
    }

    Write-Host ''
    Write-Host 'LMSP built and deployed successfully.' -ForegroundColor Green
    Write-Host "Installed to: $InstallFolder"
    Write-Host 'Restart SPT and check BepInEx/LogOutput.log for the LMSP load and patch summary.'
}
finally {
    Pop-Location
}
