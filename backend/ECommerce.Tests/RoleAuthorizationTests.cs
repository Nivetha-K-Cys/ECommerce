using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Xunit;
namespace ECommerce.Tests;
public class RoleAuthorizationTests {
 [Theory][InlineData("Admin",true)][InlineData("Customer",false)]
 public async Task AdminRequirementChecksRole(string role,bool allowed) {
  var requirement=new RolesAuthorizationRequirement(new[]{"Admin"});
  var principal=new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Role,role)},"test"));
  var context=new AuthorizationHandlerContext(new[]{requirement},principal,null);
  await requirement.HandleAsync(context); Assert.Equal(allowed,context.HasSucceeded);
 }
}
