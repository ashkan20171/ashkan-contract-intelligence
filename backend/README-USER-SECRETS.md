# Configure local development secrets

The API project has a `UserSecretsId` so .NET User Secrets can store development-only credentials outside the repository.

From PowerShell, run:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\backend\Configure-Development-Secrets.ps1
```

The script asks for the bootstrap administrator username, email, display name, and password (password input is masked). It generates a random JWT signing key and stores all values using `dotnet user-secrets`. It does not print the password or signing key.

Then start the API:

```powershell
dotnet run --project .\backend\src\Ashkan.ContractIntelligence.Api\Ashkan.ContractIntelligence.Api.csproj --launch-profile Ashkan.ContractIntelligence.Api
```

Important:
- The first-start bootstrap creates the administrator only if that username does not already exist in the configured organization.
- It does not overwrite an existing account's password. If the username already exists, use the application's authorized password-reset workflow or reset it through a controlled administrative procedure.
- User Secrets are for local development only. Use a managed secret store/environment variables for deployment.
- Do not commit `secrets.json`, passwords, or JWT signing keys.
