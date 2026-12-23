using Ashkan.ContractIntelligence.Domain;
using Microsoft.EntityFrameworkCore;
namespace Ashkan.ContractIntelligence.Infrastructure;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public Guid CurrentTenantId { get; set; }
    public DbSet<Organization> Organizations => Set<Organization>(); public DbSet<Department> Departments => Set<Department>(); public DbSet<UserAccount> Users => Set<UserAccount>(); public DbSet<Role> Roles => Set<Role>(); public DbSet<Permission> Permissions => Set<Permission>(); public DbSet<ContractRequest> ContractRequests => Set<ContractRequest>(); public DbSet<Contract> Contracts => Set<Contract>(); public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<UserAccount>().HasIndex(x => new { x.TenantId, x.Username }).IsUnique(); b.Entity<UserAccount>().HasIndex(x => new { x.TenantId, x.Email }).IsUnique();
        b.Entity<Department>().HasIndex(x => new { x.TenantId, x.Code }).IsUnique(); b.Entity<Role>().HasIndex(x => new { x.TenantId, x.Name }).IsUnique(); b.Entity<Permission>().HasIndex(x => x.Code).IsUnique();
        b.Entity<RolePermission>().HasKey(x => new { x.RoleId, x.PermissionId }); b.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId }); b.Entity<UserDepartmentScope>().HasKey(x => new { x.UserId, x.DepartmentId });
        b.Entity<UserAccount>().Property(x => x.Username).HasMaxLength(100); b.Entity<UserAccount>().Property(x => x.Email).HasMaxLength(256); b.Entity<UserAccount>().Property(x => x.DisplayName).HasMaxLength(200);
        b.Entity<Organization>().Property(x => x.Name).HasMaxLength(200);
        foreach (var type in b.Model.GetEntityTypes().Where(t => typeof(ITenantEntity).IsAssignableFrom(t.ClrType))) { var method = typeof(AppDbContext).GetMethod(nameof(ApplyTenantFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.MakeGenericMethod(type.ClrType); method.Invoke(this, new object[] { b }); }
    }
    private void ApplyTenantFilter<TEntity>(ModelBuilder builder) where TEntity : class, ITenantEntity => builder.Entity<TEntity>().HasQueryFilter(x => x.TenantId == CurrentTenantId);
}
