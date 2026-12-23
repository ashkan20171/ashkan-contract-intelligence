namespace Ashkan.ContractIntelligence.Application;

public static class PermissionCodes
{
    public const string RequestsRead = "requests.read", RequestsCreate = "requests.create", RequestsUpdate = "requests.update";
    public const string ContractsRead = "contracts.read", ContractsCreate = "contracts.create", ContractsUpdate = "contracts.update", ContractsApprove = "contracts.approve";
    public const string UsersManage = "users.manage", AccessManage = "access.manage";
}

public sealed record CurrentActor(Guid UserId, Guid TenantId, IReadOnlySet<Guid> DepartmentIds, IReadOnlySet<string> Permissions, bool HasAllDepartmentAccess = false);
public static class AccessEvaluator
{
    public static bool CanAccessDepartment(CurrentActor actor, Guid tenantId, Guid departmentId) => actor.TenantId == tenantId && (actor.HasAllDepartmentAccess || actor.DepartmentIds.Contains(departmentId));
    public static bool HasPermission(CurrentActor actor, string permission) => actor.Permissions.Contains(permission);
    public static void Ensure(CurrentActor actor, string permission, Guid tenantId, Guid departmentId)
    {
        if (!HasPermission(actor, permission)) throw new UnauthorizedAccessException("Required permission is missing.");
        if (!CanAccessDepartment(actor, tenantId, departmentId)) throw new UnauthorizedAccessException("Department scope does not allow access to this record.");
    }
}
