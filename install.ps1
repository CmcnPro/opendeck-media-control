$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot 'plugin\com.local.mediacontrol.sdPlugin'
$destination = Join-Path $env:APPDATA 'opendeck\plugins\com.local.mediacontrol.sdPlugin'
if (!(Test-Path (Join-Path $source 'MediaControl.exe'))) { throw 'Plugin build not found.' }
if (Test-Path $destination) { throw "Destination already exists: $destination. Back up and remove it first." }
New-Item -ItemType Directory -Force -Path (Split-Path $destination) | Out-Null
Copy-Item -Recurse $source $destination
Write-Host "Installed: $destination"
Write-Host 'Please completely exit and restart OpenDeck.'
