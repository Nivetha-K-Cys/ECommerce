using System.IdentityModel.Tokens.Jwt;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.IdentityModel.Tokens;
using Xunit;
namespace ECommerce.Tests;
public class JwtTests {
 private readonly JwtTokenService tokens=new(new string('k',64));
 private readonly JwtSecurityTokenHandler handler=new(){MapInboundClaims=false};
 [Theory][InlineData("Admin",true)][InlineData("Customer",false)] public void ValidTokenHasExpectedRole(string role,bool admin) {
  var token=tokens.Create(new AppUser{UserId=1,Name="Test",Role=role});
  var principal=handler.ValidateToken(token,tokens.Validation(),out _); Assert.Equal(admin,principal.IsInRole("Admin")); Assert.True(principal.IsInRole(role));
 }
 [Fact] public void InvalidSignatureRejected(){var bad=new JwtTokenService(new string('x',64)).Create(new AppUser{UserId=1}); Assert.ThrowsAny<SecurityTokenException>(()=>handler.ValidateToken(bad,tokens.Validation(),out _));}
 [Fact] public void ExpiredTokenRejected(){var token=tokens.Create(new AppUser{UserId=1},DateTime.UtcNow.AddMinutes(-1)); Assert.Throws<SecurityTokenExpiredException>(()=>handler.ValidateToken(token,tokens.Validation(),out _));}
}
