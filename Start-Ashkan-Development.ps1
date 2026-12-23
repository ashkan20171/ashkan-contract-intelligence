$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$apiProject = Join-Path $root 'backend/src/Ashkan.ContractIntelligence.Api/Ashkan.ContractIntelligence.Api.csproj'
$frontend = Join-Path $root 'ashkan-v2'
$apiUrl = 'https://localhost:7001/health'

Write-Host 'Ashkan Contract Intelligence - Development launcher' -ForegroundColor Cyan
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host '.NET SDK 8 is not installed or not on PATH. Install .NET 8 SDK, reopen terminal, and retry.' -ForegroundColor Red
    exit 1
}

$tcp = New-Object System.Net.Sockets.TcpClient
try { $tcp.Connect('127.0.0.1', 7001); $apiRunning = $true }
catch { $apiRunning = $false }
finally { $tcp.Dispose() }

if (-not $apiRunning) {
    Write-Host 'API is not running. Starting ASP.NET Core API on https://localhost:7001 ...' -ForegroundColor Yellow
    $apiArgs = "run --project `"$apiProject`" --launch-profile Ashkan.ContractIntelligence.Api"
    Start-Process -FilePath 'dotnet' -ArgumentList $apiArgs -WorkingDirectory (Join-Path $root 'backend') -PassThru | Out-Null
} else {
    Write-Host 'API is already listening on port 7001.' -ForegroundColor Green
}

$ready = $false
for ($i = 0; $i -lt 40; $i++) {
    Start-Sleep -Seconds 1
    $tcp = New-Object System.Net.Sockets.TcpClient
    try { $tcp.Connect('127.0.0.1', 7001); $ready = $true; break }
    catch { }
    finally { $tcp.Dispose() }
}
if (-not $ready) {
    Write-Host 'API did not start. Run this command manually and inspect the error:' -ForegroundColor Red
    Write-Host "dotnet run --project `"$apiProject`" --launch-profile Ashkan.ContractIntelligence.Api"
    exit 1
}

Write-Host 'API port is reachable. Checking health endpoint...' -ForegroundColor Green
try {
    $curl = Get-Command curl.exe -ErrorAction SilentlyContinue
    if ($curl) { & curl.exe -k --silent --show-error $apiUrl }
    else { Write-Host 'Open https://localhost:7001/health in a browser to inspect API and database status.' }
} catch { Write-Host 'API is running; inspect https://localhost:7001/health in your browser.' -ForegroundColor Yellow }

Set-Location $frontend
if (-not (Test-Path (Join-Path $frontend 'node_modules'))) {
    npm install
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
Write-Host 'Starting Vite on http://127.0.0.1:5173 ...' -ForegroundColor Cyan
npm run dev
