# Ashkan Contract Intelligence 3.0.11 — Tenant Filter Compile Fix

## Fix in this release
The API compile error `CS0120` in `AppDbContext.cs` was caused by a `static` generic helper trying to read the instance property `CurrentTenantId`. The tenant query-filter helper is now an instance method, and reflection invokes it on the current `AppDbContext` instance. The global tenant filter remains enabled; it has not been removed or bypassed.

## Run on Windows
From the extracted project root, open CMD or PowerShell:

```powershell
dotnet restore .\backend\Ashkan.ContractIntelligence.sln
dotnet build .\backend\Ashkan.ContractIntelligence.sln
dotnet run --project .\backend\src\Ashkan.ContractIntelligence.Api\Ashkan.ContractIntelligence.Api.csproj --launch-profile Ashkan.ContractIntelligence.Api
```

In a second terminal:

```powershell
cd .\ashkan-v2
npm install
npm run dev
```

API health endpoint: `https://localhost:7001/health`.

## Important verification
The package archive was validated. This environment does not have the .NET SDK, so a real .NET compilation and SQL Server integration test could not be run here. Please run `dotnet build` locally and share the complete output if any further error appears. Do not remove tenant filters to work around errors; they protect organization data isolation.
"# ashkan-contract-intelligence" 
