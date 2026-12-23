using Ashkan.ContractIntelligence.Application;
using Xunit;
namespace Ashkan.ContractIntelligence.Tests;
public sealed class AccessEvaluatorTests
{
    [Fact] public void UserCanAccessAssignedDepartment() { var tenant=Guid.NewGuid(); var dept=Guid.NewGuid(); var actor=new CurrentActor(Guid.NewGuid(),tenant,new HashSet<Guid>{dept},new HashSet<string>{PermissionCodes.ContractsRead}); Assert.True(AccessEvaluator.CanAccessDepartment(actor,tenant,dept)); }
    [Fact] public void UserCannotAccessUnassignedDepartment() { var actor=new CurrentActor(Guid.NewGuid(),Guid.NewGuid(),new HashSet<Guid>(),new HashSet<string>{PermissionCodes.ContractsRead}); Assert.False(AccessEvaluator.CanAccessDepartment(actor,actor.TenantId,Guid.NewGuid())); }
    [Fact] public void PermissionAndScopeAreBothRequired() { var tenant=Guid.NewGuid(); var dept=Guid.NewGuid(); var actor=new CurrentActor(Guid.NewGuid(),tenant,new HashSet<Guid>{dept},new HashSet<string>()); Assert.Throws<UnauthorizedAccessException>(()=>AccessEvaluator.Ensure(actor,PermissionCodes.ContractsRead,tenant,dept)); }
}
