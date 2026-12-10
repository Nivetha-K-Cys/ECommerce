using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerce.API.Models;
using Microsoft.IdentityModel.Tokens;
namespace ECommerce.API.Services;
public sealed class JwtTokenService {
 public const string Issuer = "ECommerce.API";
 public const string Audience = "ECommerce.Angular";
 private readonly SymmetricSecurityKey key;
 public JwtTokenService(string secret) {
  if (Encoding.UTF8.GetByteCount(secret)<32) throw new ArgumentException("JWT key must have at least 32 bytes.");
  key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
 }
 public string Create(AppUser u, DateTime? expires=null) {
  var now=DateTime.UtcNow; var end=expires ?? now.AddMinutes(30);
  var claims=new[] { new Claim("sub",u.UserId.ToString()), new Claim("name",u.Name), new Claim("role",u.Role), new Claim("jti",Guid.NewGuid().ToString()) };
  return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(Issuer,Audience,claims, end<=now ? end.AddMinutes(-1):now,end,new SigningCredentials(key,SecurityAlgorithms.HmacSha256)));
 }
 public TokenValidationParameters Validation() => new() {
  ValidateIssuer=true,ValidIssuer=Issuer,ValidateAudience=true,ValidAudience=Audience,
  ValidateIssuerSigningKey=true,IssuerSigningKey=key,RequireSignedTokens=true,RequireExpirationTime=true,
  ValidateLifetime=true,ClockSkew=TimeSpan.Zero,NameClaimType="name",RoleClaimType="role",ValidAlgorithms=new[]{SecurityAlgorithms.HmacSha256}
 };
}
