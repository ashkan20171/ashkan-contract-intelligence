using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Ashkan.ContractIntelligence.Application;
using Ashkan.ContractIntelligence.Domain;
using Ashkan.ContractIntelligence.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
var jwtKey = builder.Configuration["Jwt:SigningKey"];
if (string.IsNullOrWhiteSpace(jwtKey) && builder.Environment.IsDevelopment())
{
    // Development-only fallback. Configure a private key with User Secrets before any shared deployment.
    jwtKey = "Ashkan-Contract-Intelligence-DEV-ONLY-Signing-Key-Change-Before-Deployment-2026";
    builder.Logging.AddConsole();
}
if (string.IsNullOrWhiteSpace(jwtKey)) throw new InvalidOperationException("Jwt:SigningKey is required. Configure it with User Secrets or environment variables.");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32) throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 bytes.");
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connection));
builder.Services.AddScoped<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = true, ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidateAudience = true, ValidAudience = builder.Configuration["Jwt:Audience"], ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)), ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30), NameClaimType = ClaimTypes.Name, RoleClaimType = ClaimTypes.Role };
});
builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>()).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseExceptionHandler(error => error.Run(async context => { context.Response.StatusCode = StatusCodes.Status500InternalServerError; await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred." }); }));
app.UseCors("frontend"); app.UseAuthentication(); app.UseAuthorization();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

// First-run database creation and optional administrator bootstrap. Supply credentials through environment variables/User Secrets.
await using (var scope = app.Services.CreateAsyncScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        var username = builder.Configuration["BootstrapAdmin:Username"];
        var password = builder.Configuration["BootstrapAdmin:Password"];
        if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
        {
            var orgName = builder.Configuration["Organization:Name"] ?? "سازمان مادر تخصصی میثاق";
            var org = await db.Organizations.FirstOrDefaultAsync(x => x.Name == orgName);
            if (org is null) { org = new Organization { Name = orgName }; db.Organizations.Add(org); await db.SaveChangesAsync(); }
            var existing = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.TenantId == org.Id && x.Username == username);
            if (existing is null)
            {
                var permissions = new[] { PermissionCodes.RequestsRead, PermissionCodes.RequestsCreate, PermissionCodes.RequestsUpdate, PermissionCodes.ContractsRead, PermissionCodes.ContractsCreate, PermissionCodes.ContractsUpdate, PermissionCodes.ContractsApprove, PermissionCodes.UsersManage, PermissionCodes.AccessManage };
                var role = new Role { TenantId = org.Id, Name = "System Administrator" };
                foreach (var code in permissions)
                {
                    var permission = await db.Permissions.FirstOrDefaultAsync(x => x.Code == code);
                    if (permission is null) { permission = new Permission { Code = code, Description = code }; db.Permissions.Add(permission); }
                    role.Permissions.Add(new RolePermission { Permission = permission });
                }
                var user = new UserAccount { TenantId = org.Id, Username = username, Email = builder.Configuration["BootstrapAdmin:Email"] ?? $"{username}@local.invalid", DisplayName = builder.Configuration["BootstrapAdmin:DisplayName"] ?? username, IsActive = true };
                user.PasswordHash = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserAccount>>().HashPassword(user, password);
                user.Roles.Add(new UserRole { Role = role }); db.Users.Add(user); await db.SaveChangesAsync();
            }
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Database initialization failed. The API will start, but database-backed endpoints will return a service error until SQL Server is available and configured.");
    }
}

app.MapGet("/health", async Task<IResult> (AppDbContext db, CancellationToken ct) =>
{
    try { var canConnect = await db.Database.CanConnectAsync(ct); if (!canConnect) return Results.Json(new { status = "degraded", database = "unavailable", error = "SQL Server connection failed. Check ConnectionStrings:DefaultConnection and SQL Server availability." }, statusCode: StatusCodes.Status503ServiceUnavailable); return Results.Ok(new { status = "healthy", database = "connected", service = "Ashkan Contract Intelligence API" }); }
    catch (Exception ex) { app.Logger.LogWarning(ex, "Health check could not connect to SQL Server."); return Results.Json(new { status = "degraded", database = "unavailable", error = "SQL Server connection failed. Check ConnectionStrings:DefaultConnection and SQL Server availability." }, statusCode: StatusCodes.Status503ServiceUnavailable); }
});
app.MapPost("/api/auth/login", async Task<IResult> (LoginRequest request, AppDbContext db, IPasswordHasher<UserAccount> hasher, IConfiguration config, ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) return Results.BadRequest(new { error = "نام کاربری و گذرواژه الزامی است." });
    try
    {
        var account = await db.Users.IgnoreQueryFilters().Include(x => x.Roles).ThenInclude(x => x.Role).ThenInclude(x => x.Permissions).ThenInclude(x => x.Permission).Include(x => x.DepartmentScopes).FirstOrDefaultAsync(x => x.IsActive && (x.Username == request.Username || x.Email == request.Username));
        if (account is null || hasher.VerifyHashedPassword(account, account.PasswordHash, request.Password) == PasswordVerificationResult.Failed) return Results.Unauthorized();
        account.LastLoginAt = DateTimeOffset.UtcNow; await db.SaveChangesAsync();
        var permissions = account.Roles.SelectMany(x => x.Role.Permissions).Select(x => x.Permission.Code).Distinct().ToArray();
        var departments = account.DepartmentScopes.Select(x => x.DepartmentId).ToArray();
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, account.Id.ToString()), new(ClaimTypes.NameIdentifier, account.Id.ToString()), new(ClaimTypes.Name, account.DisplayName), new("tenant_id", account.TenantId.ToString()) };
        claims.AddRange(account.Roles.Select(x => new Claim(ClaimTypes.Role, x.Role.Name)));
        claims.AddRange(permissions.Select(x => new Claim("permission", x)));
        claims.AddRange(departments.Select(x => new Claim("department_id", x.ToString())));
        if (account.Roles.Any(x => x.Role.Name == "System Administrator")) claims.Add(new Claim("scope", "all_departments"));
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!));
        var token = new JwtSecurityToken(config["Jwt:Issuer"], config["Jwt:Audience"], claims, expires: DateTime.UtcNow.AddMinutes(30), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return Results.Ok(new { accessToken = new JwtSecurityTokenHandler().WriteToken(token), expiresAt = token.ValidTo, user = new { id = account.Id, username = account.Username, displayName = account.DisplayName, email = account.Email, roles = account.Roles.Select(x => x.Role.Name), permissions, departmentIds = departments, tenantId = account.TenantId } });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Login failed because the identity database could not be queried.");
        return Results.Json(new { error = "سرویس ورود به پایگاه داده دسترسی ندارد. وضعیت SQL Server و Connection String را بررسی کنید." }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
});
app.MapGet("/api/me", async (ClaimsPrincipal principal, AppDbContext db) =>
{
    if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) || !Guid.TryParse(principal.FindFirstValue("tenant_id"), out var tenantId)) return Results.Unauthorized();
    db.CurrentTenantId = tenantId;
    var user = await db.Users.AsNoTracking().Include(x => x.Roles).ThenInclude(x => x.Role).FirstOrDefaultAsync(x => x.Id == userId && x.IsActive);
    if (user is null) return Results.Unauthorized();
    return Results.Ok(new { id = user.Id, username = user.Username, displayName = user.DisplayName, email = user.Email, roles = user.Roles.Select(x => x.Role.Name), permissions = principal.FindAll("permission").Select(x => x.Value), departmentIds = principal.FindAll("department_id").Select(x => x.Value), tenantId });
}).RequireAuthorization();
app.MapGet("/api/contracts", async (ClaimsPrincipal principal, AppDbContext db, CancellationToken ct) =>
{
    if (!principal.HasClaim("permission", PermissionCodes.ContractsRead)) return Results.Forbid();
    var tenant = Guid.Parse(principal.FindFirstValue("tenant_id")!); var departments = principal.FindAll("department_id").Select(x => Guid.Parse(x.Value)).ToArray(); var allDepartments = principal.HasClaim("scope", "all_departments");
    db.CurrentTenantId = tenant; var query = db.Contracts.AsNoTracking().Where(x => allDepartments || departments.Contains(x.DepartmentId));
    return Results.Ok(await query.OrderByDescending(x => x.ContractNumber).ToListAsync(ct));
}).RequireAuthorization();
app.MapPost("/api/contracts", async (CreateContractRequest request, ClaimsPrincipal principal, AppDbContext db, CancellationToken ct) =>
{
    if (!principal.HasClaim("permission", PermissionCodes.ContractsCreate)) return Results.Forbid();
    var tenant = Guid.Parse(principal.FindFirstValue("tenant_id")!); var departments = principal.FindAll("department_id").Select(x => Guid.Parse(x.Value)).ToArray();
    if (!principal.HasClaim("scope", "all_departments") && !departments.Contains(request.DepartmentId)) return Results.Forbid();
    db.CurrentTenantId = tenant;
    var entity = new Contract { TenantId = tenant, DepartmentId = request.DepartmentId, ContractNumber = request.ContractNumber, Title = request.Title, Value = request.Value, StartDate = request.StartDate, EndDate = request.EndDate };
    db.Contracts.Add(entity); db.AuditLogs.Add(new() { TenantId = tenant, ActorId = Guid.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!), Action = "contract.created", EntityType = "Contract", EntityId = entity.Id.ToString() });
    await db.SaveChangesAsync(ct); return Results.Created($"/api/contracts/{entity.Id}", entity);
}).RequireAuthorization();
app.Run();

public sealed record LoginRequest(string Username, string Password);
public sealed record CreateContractRequest(Guid DepartmentId, string ContractNumber, string Title, decimal? Value, DateOnly? StartDate, DateOnly? EndDate);
