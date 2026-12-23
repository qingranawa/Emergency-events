param([Parameter(Mandatory = $true)][string]$ServerPath)

$ErrorActionPreference = 'Stop'

$steamRoot = Join-Path $env:RUNNER_TEMP 'steamcmd'
$archive = Join-Path $env:RUNNER_TEMP 'steamcmd.zip'
New-Item -ItemType Directory -Force -Path $ServerPath, $steamRoot | Out-Null
$installRoot = $ServerPath
Invoke-WebRequest -Uri 'https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip' -OutFile $archive
Expand-Archive -Path $archive -DestinationPath $steamRoot -Force
$steamcmd = Join-Path $steamRoot 'steamcmd.exe'
if (-not (Test-Path $steamcmd)) { throw 'Valve SteamCMD Windows client was not found after extraction.' }

$preflightArgs = @('+login', 'anonymous', '+app_info_update', '1', '+app_info_print', '996560', '+quit')
$preflightSucceeded = $false
for ($attempt = 1; $attempt -le 3; $attempt++) {
    $preflightOutput = & $steamcmd @preflightArgs 2>&1
    $preflightResult = $LASTEXITCODE
    $preflightOutput | Write-Output
    if ($preflightResult -eq 0) {
        $preflightSucceeded = $true
        break
    }
    if ($attempt -lt 3) { Start-Sleep -Seconds 5 }
}
if (-not $preflightSucceeded) { throw "SteamCMD could not fetch public SCP:SL app metadata (exit code $preflightResult)." }

$steamArgs = @(
    '+force_install_dir', $ServerPath,
    '+login', 'anonymous',
    '+@sSteamCmdForcePlatformType', 'windows',
    '+app_update', '996560', 'validate', '+quit'
)
function Find-ServerInstallation([string]$Root) {
    $assembly = Get-ChildItem -LiteralPath $Root -Filter 'UnityEngine.CoreModule.dll' -File -Recurse -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($null -eq $assembly -or $assembly.Directory.Name -ne 'Managed' -or $assembly.Directory.Parent.Name -notlike '*_Data') {
        return $null
    }
    $managedPath = $assembly.Directory.FullName
    $serverDirectory = Split-Path -Parent (Split-Path -Parent $managedPath)
    $requiredFiles = @(
        (Join-Path $managedPath 'Assembly-CSharp-firstpass.dll'),
        (Join-Path $managedPath 'UnityEngine.CoreModule.dll'),
        (Join-Path $managedPath 'UnityEngine.PhysicsModule.dll'),
        (Join-Path $managedPath 'Mirror.dll')
    )
    $missingFiles = @($requiredFiles | Where-Object { -not (Test-Path $_) })
    if ($missingFiles.Count -ne 0) {
        return $null
    }
    return [pscustomobject]@{ ServerPath = $serverDirectory; ManagedPath = $managedPath }
}
$managed = $null
$serverPath = $null
$installed = $false
for ($attempt = 1; $attempt -le 3; $attempt++) {
    $installOutput = & $steamcmd @steamArgs 2>&1
    $result = $LASTEXITCODE
    $installOutput | Write-Output
    $serverInstallation = Find-ServerInstallation $installRoot
    if ($null -ne $serverInstallation) {
        $serverPath = $serverInstallation.ServerPath
        $managed = $serverInstallation.ManagedPath
        $installed = $true
        break
    }
    if ($attempt -lt 3) { Start-Sleep -Seconds 5 }
}
if (-not $installed) {
    Write-Output "Official SCP:SL app 996560 did not install the required Managed assemblies under $installRoot (last SteamCMD exit $result)."
    Get-ChildItem -LiteralPath $installRoot -File -Recurse -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -like 'Assembly-CSharp*.dll' -or $_.Name -in @('UnityEngine.CoreModule.dll', 'UnityEngine.PhysicsModule.dll', 'Mirror.dll', 'MEC.dll', 'LocalAdmin.exe') } |
        Select-Object -ExpandProperty FullName |
        Write-Output
    throw 'SteamCMD installation layout did not contain the required official server files.'
}
Add-Content -Path $env:GITHUB_ENV -Value "SL_REFERENCES=$managed"
if ($env:GITHUB_STEP_SUMMARY) {
    Add-Content -Path $env:GITHUB_STEP_SUMMARY -Value '- Official SteamCMD SCP:SL app 996560 installed in the Windows runner; managed API references remained local to the job.'
}
Add-Content -Path $env:GITHUB_ENV -Value "SCPSL_SERVER_PATH=$serverPath"
