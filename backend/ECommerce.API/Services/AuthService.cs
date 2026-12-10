using System.ComponentModel.DataAnnotations;
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Services;
public sealed class AuthService(IUserRepository users, IPasswordHasher<AppUser> hasher, JwtTokenService tokens) {
 public static UserDto ToDto(AppUser u)=>new(u.UserId,u.Name,u.Email,u.Role);
 public async Task<UserDto> Register(RegisterRequest r) {
  if (string.IsNullOrWhiteSpace(r.Name) || r.Name.Trim().Length<2 || r.Name.Length>150 || string.IsNullOrWhiteSpace(r.Email) || r.Email.Length>254 || !new EmailAddressAttribute().IsValid(r.Email) || string.IsNullOrEmpty(r.Password) || r.Password.Length<12 || r.Password.Length>128) throw new CatalogException(400,"Invalid registration details.");
  var email=r.Email.Trim().ToLowerInvariant();
  if(await users.FindByEmail(email)!=null) throw new CatalogException(409,"Email already registered.");
  var user=new AppUser{Name=r.Name.Trim(),Email=email,Role="Customer",IsActive=true};
  user.PasswordHash=hasher.HashPassword(user,r.Password);
  try { await users.Add(user); }
  catch(DbUpdateException e) when(e.InnerException is SqlException sql && (sql.Number==2601 || sql.Number==2627)) { throw new CatalogException(409,"Email already registered."); }
  return ToDto(user);
 }
 public async Task<AuthResponse> Login(LoginRequest r) {
  var user=await users.FindByEmail(r.Email.Trim().ToLowerInvariant());
  if(user==null || !user.IsActive) throw new CatalogException(401,"Invalid email or password.");
  var result=hasher.VerifyHashedPassword(user,user.PasswordHash,r.Password);
  if(result==PasswordVerificationResult.Failed) throw new CatalogException(401,"Invalid email or password.");
  if(result==PasswordVerificationResult.SuccessRehashNeeded) { user.PasswordHash=hasher.HashPassword(user,r.Password); await users.Save(); }
  return new(tokens.Create(user),ToDto(user));
 }
}
