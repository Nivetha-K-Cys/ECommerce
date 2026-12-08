param([Parameter(Mandatory=$true)][string]$Server)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run([string]$Exe, [string[]]$Arguments) {
    & $Exe @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$Exe failed (exit $LASTEXITCODE). See the error above." }
}
$connection = "Server=$Server;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;"
$env:ConnectionStrings__DefaultConnection = $connection
@{ ConnectionStrings = @{ DefaultConnection = $connection } } | ConvertTo-Json | Set-Content -Encoding UTF8 backend/ECommerce.API/appsettings.Development.json
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Run 'dotnet' @('--version')
Run 'node' @('--version')
Run 'dotnet' @('restore','backend/ECommerce.Tests')
if (-not (Test-Path '.config/dotnet-tools.json')) { Run 'dotnet' @('new','tool-manifest') }
if (-not (Select-String -Path '.config/dotnet-tools.json' -Pattern 'dotnet-ef' -Quiet)) { Run 'dotnet' @('tool','install','dotnet-ef','--version','10.0.0') } else { Run 'dotnet' @('tool','restore') }
if (-not (Test-Path 'backend/ECommerce.API/Migrations/*_InitialCreate.cs')) { Run 'dotnet' @('ef','migrations','add','InitialCreate','--project','backend/ECommerce.API') }
Run 'dotnet' @('ef','database','update','--project','backend/ECommerce.API')
Run 'dotnet' @('ef','migrations','script','--idempotent','--project','backend/ECommerce.API','--output',(Join-Path $PSScriptRoot 'database/schema.sql'))
Run 'dotnet' @('test','backend/ECommerce.Tests')
Push-Location frontend
try {
    Run 'npm.cmd' @('install')
    Run 'npm.cmd' @('test','--','--no-watch','--no-progress')
    Run 'npm.cmd' @('run','build')
} finally { Pop-Location }
Write-Host 'Setup and tests completed. Start API and frontend in separate terminals.'
