param([Parameter(Mandatory = $true)][string]$ServerPath)

$ErrorActionPreference = 'Stop'

$steamRoot = Join-Path $env:RUNNER_TEMP 'steamcmd'
$archive = Join-Path $env:RUNNER_TEMP 'steamcmd.zip'
New-Item -ItemType Directory -Force -Path $ServerPath, $steamRoot | Out-Null
Invoke-WebRequest -Uri 'https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip' -OutFile $archive
Expand-Archive -Path $archive -DestinationPath $steamRoot -Force
$steamcmd = Join-Path $steamRoot 'steamcmd.exe'
if (-not (Test-Path $steamcmd)) { throw 'Valve SteamCMD Windows client was not found after extraction.' }

$steamArgs = @(
    '+force_install_dir', $ServerPath,
    '+login', 'anonymous',
    '+@sSteamCmdForcePlatformType', 'windows',
    '+app_update', '996560', 'validate', '+quit'
)
& $steamcmd @steamArgs
$result = $LASTEXITCODE
if ($result -eq 42) {
    & $steamcmd @steamArgs
    $result = $LASTEXITCODE
}
if ($result -ne 0) { throw "SteamCMD failed with exit code $result." }

$managed = Join-Path $ServerPath 'SCPSL_Data/Managed'
foreach ($assembly in @('Assembly-CSharp.dll', 'UnityEngine.CoreModule.dll', 'MEC.dll')) {
    if (-not (Test-Path (Join-Path $managed $assembly))) {
        throw "Official SCP:SL server assembly is missing: $managed/$assembly"
    }
}
Add-Content -Path $env:GITHUB_ENV -Value "SL_REFERENCES=$managed"
if ($env:GITHUB_STEP_SUMMARY) {
    Add-Content -Path $env:GITHUB_STEP_SUMMARY -Value '- Official SteamCMD SCP:SL app 996560 installed in the Windows runner; managed API references remained local to the job.'
}
Add-Content -Path $env:GITHUB_ENV -Value "SCPSL_SERVER_PATH=$ServerPath"
