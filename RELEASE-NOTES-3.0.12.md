# Ashkan Contract Intelligence 3.0.12

## Fixes
- Added a stable `UserSecretsId` to the ASP.NET Core API project, fixing `dotnet user-secrets list/set` for this project.
- Added a PowerShell setup script that securely prompts for local bootstrap administrator details and generates a random JWT signing key.
- Added setup documentation and clarified that an existing account's password is not silently overwritten by first-start bootstrap.

## Validation
- ZIP archive integrity checked after packaging.
- .NET build and SQL Server connectivity must be verified on the user's Windows environment; they were not run in this environment.
