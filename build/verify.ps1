# The single quality gate, used by developers, agents and CI.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

function Invoke-Step([string]$Name, [scriptblock]$Command) {
    Write-Host "== $Name =="
    & $Command
    if ($LASTEXITCODE -ne 0) { Write-Host "FAILED: $Name"; exit $LASTEXITCODE }
}

Invoke-Step 'restore' { dotnet restore App.slnx }
Invoke-Step 'format'  { dotnet format App.slnx --verify-no-changes --no-restore }
Invoke-Step 'build'   { dotnet build App.slnx -c Release --no-restore }
Invoke-Step 'test'    { dotnet test App.slnx -c Release --no-build --filter "TestCategory!=E2E" --logger trx }
Write-Host 'GATE PASSED'
