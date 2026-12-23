# Dot-source before project commands. Process scope only.
$work = Join-Path $PSScriptRoot '..\Builds\Work'
foreach ($name in 'Temp','Pip','Npm','DotNet','Python') {
 New-Item -ItemType Directory -Force -Path (Join-Path $work $name) | Out-Null
}
$env:TEMP=$env:TMP=(Resolve-Path "$work\Temp").Path
$env:PIP_CACHE_DIR=(Resolve-Path "$work\Pip").Path
$env:npm_config_cache=(Resolve-Path "$work\Npm").Path
$env:DOTNET_CLI_HOME=(Resolve-Path "$work\DotNet").Path
$env:PYTHONPYCACHEPREFIX=(Resolve-Path "$work\Python").Path
