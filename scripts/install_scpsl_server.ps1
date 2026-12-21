param([Parameter(Mandatory = $true)][string]$ServerPath)

$ErrorActionPreference = 'Stop'

$steamRoot = Join-Path $env:RUNNER_TEMP 'steamcmd'
$archive = Join-Path $env:RUNNER_TEMP 'steamcmd.zip'
New-Item -ItemType Directory -Force -Path $ServerPath, $steamRoot | Out-Null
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
$managed = Join-Path $ServerPath 'SCPSL_Data/Managed'
$requiredFiles = @(
    (Join-Path $ServerPath 'LocalAdmin'),
    (Join-Path $managed 'Assembly-CSharp.dll'),
    (Join-Path $managed 'UnityEngine.CoreModule.dll'),
    (Join-Path $managed 'MEC.dll')
)
$installed = $false
for ($attempt = 1; $attempt -le 3; $attempt++) {
    $installOutput = & $steamcmd @steamArgs 2>&1
    $result = $LASTEXITCODE
    $installOutput | Write-Output
    $missingFiles = @($requiredFiles | Where-Object { -not (Test-Path $_) })
    if ($missingFiles.Count -eq 0) {
        $installed = $true
        break
    }
    if ($attempt -lt 3) { Start-Sleep -Seconds 5 }
}
if (-not $installed) { throw "Official SCP:SL app 996560 did not install required server files (last SteamCMD exit $result)." }
Add-Content -Path $env:GITHUB_ENV -Value "SL_REFERENCES=$managed"
if ($env:GITHUB_STEP_SUMMARY) {
    Add-Content -Path $env:GITHUB_STEP_SUMMARY -Value '- Official SteamCMD SCP:SL app 996560 installed in the Windows runner; managed API references remained local to the job.'
}
Add-Content -Path $env:GITHUB_ENV -Value "SCPSL_SERVER_PATH=$ServerPath"
