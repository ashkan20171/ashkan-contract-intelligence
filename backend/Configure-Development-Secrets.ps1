$ErrorActionPreference = 'Stop'
$apiProject = Join-Path $PSScriptRoot 'src\Ashkan.ContractIntelligence.Api\Ashkan.ContractIntelligence.Api.csproj'
if (-not (Test-Path $apiProject)) { throw "API project not found: $apiProject" }

$username = Read-Host 'Admin username'
$email = Read-Host 'Admin email'
$displayName = Read-Host 'Admin display name'
if ([string]::IsNullOrWhiteSpace($username) -or [string]::IsNullOrWhiteSpace($email) -or [string]::IsNullOrWhiteSpace($displayName)) {
    throw 'Username, email and display name are required.'
}
$securePassword = Read-Host 'Admin password' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
try { $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) }
finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
if ($password.Length -lt 12) { $password = $null; throw 'Use an administrator password with at least 12 characters.' }

$bytes = New-Object byte[] 48
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
$jwtKey = [Convert]::ToBase64String($bytes)

try {
    dotnet user-secrets set 'BootstrapAdmin:Username' $username --project $apiProject
    dotnet user-secrets set 'BootstrapAdmin:Email' $email --project $apiProject
    dotnet user-secrets set 'BootstrapAdmin:DisplayName' $displayName --project $apiProject
    dotnet user-secrets set 'BootstrapAdmin:Password' $password --project $apiProject
    dotnet user-secrets set 'Jwt:SigningKey' $jwtKey --project $apiProject
    if ($LASTEXITCODE -ne 0) { throw 'dotnet user-secrets failed. Check that the .NET 8 SDK is installed.' }
    Write-Host 'Development secrets saved. The password and JWT key were not printed.' -ForegroundColor Green
    Write-Host 'Restart the API to run the first-start administrator bootstrap.'
}
finally {
    $password = $null; $jwtKey = $null; $securePassword = $null
    [Array]::Clear($bytes, 0, $bytes.Length)
}
