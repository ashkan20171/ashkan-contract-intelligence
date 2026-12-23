# Ashkan Contract Intelligence — Backend

Open `Ashkan.ContractIntelligence.sln` in Visual Studio 2022 with the .NET 8 SDK. Run the `Ashkan.ContractIntelligence.Api` project with its launch profile; it listens on `https://localhost:7001` and `http://localhost:5001`.

## First run
- Ensure SQL Server LocalDB is installed (Visual Studio Installer → Individual components → SQL Server Express LocalDB), or change `ConnectionStrings:DefaultConnection` in `appsettings.Development.json` to your SQL Server instance.
- Trust the local HTTPS certificate once: `dotnet dev-certs https --trust`.
- The Development environment has a development-only JWT signing-key fallback so the API can start without an initial User Secrets setup. It is not safe for production. Before any shared deployment, set a private key of at least 32 bytes using User Secrets or environment variables.
- To create the first administrator, set `BootstrapAdmin:Username`, `BootstrapAdmin:Password`, `BootstrapAdmin:Email` and `BootstrapAdmin:DisplayName` through Visual Studio Manage User Secrets. If no bootstrap credentials are configured, no default account is created.

Example (PowerShell, from this API project directory):
```powershell
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "REPLACE-WITH-A-RANDOM-SECRET-AT-LEAST-32-BYTES"
dotnet user-secrets set "BootstrapAdmin:Username" "your-login"
dotnet user-secrets set "BootstrapAdmin:Password" "A-STRONG-UNIQUE-PASSWORD"
dotnet user-secrets set "BootstrapAdmin:Email" "you@example.com"
dotnet user-secrets set "BootstrapAdmin:DisplayName" "Your Display Name"
```

## Run
1. Start the API in Visual Studio (F5).
2. Open `https://localhost:7001/health`. A healthy response reports `database: connected`; HTTP 503 indicates SQL Server/connection-string configuration must be fixed.
3. Run `cd ashkan-v2`, `npm install`, `npm run dev`.
4. Sign in with the configured bootstrap username and password.

Database initialization errors are now logged without terminating the API host. The health endpoint and login return actionable database-unavailable responses rather than a generic connection failure. The frontend distinguishes network, authentication and database/server errors.

## Security and deployment
Never deploy with the Development signing-key fallback. Configure a unique secret and HTTPS. `EnsureCreated` is only for a new development database; it does not upgrade an existing schema. Use reviewed EF Core migrations for existing databases.
