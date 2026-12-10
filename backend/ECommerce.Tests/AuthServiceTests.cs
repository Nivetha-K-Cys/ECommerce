using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;
namespace ECommerce.Tests;
public class AuthServiceTests {
 private readonly Mock<IUserRepository> repo=new();
 private readonly PasswordHasher<AppUser> hasher=new();
 private AuthService Service()=>new(repo.Object,hasher,new JwtTokenService(new string('k',64)));
 [Fact] public async Task RegisterHashesPasswordAndForcesCustomer() {
  AppUser? saved=null; repo.Setup(x=>x.Add(It.IsAny<AppUser>())).Callback<AppUser>(u=>saved=u).Returns(Task.CompletedTask);
  var result=await Service().Register(new("Test User","TEST@example.test","LongPassword!123"));
  Assert.Equal("Customer",result.Role); Assert.Equal("test@example.test",saved!.Email);
  Assert.NotEqual("LongPassword!123",saved.PasswordHash);
  Assert.NotEqual(PasswordVerificationResult.Failed,hasher.VerifyHashedPassword(saved,saved.PasswordHash,"LongPassword!123"));
 }
 [Fact] public async Task DuplicateEmailIsConflict() {
  repo.Setup(x=>x.FindByEmail("test@example.test")).ReturnsAsync(new AppUser());
  Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>Service().Register(new("Test User","test@example.test","LongPassword!123")))).Status);
 }
 [Fact] public async Task ShortPasswordRejected() => Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service().Register(new("Test User","test@example.test","short")))).Status);
 [Theory][InlineData(true,true,200)][InlineData(true,false,401)][InlineData(false,true,401)]
 public async Task LoginChecksPasswordAndActive(bool active,bool correct,int status) {
  var user=new AppUser{UserId=1,Email="test@example.test",Role="Customer",IsActive=active}; user.PasswordHash=hasher.HashPassword(user,"LongPassword!123");
  repo.Setup(x=>x.FindByEmail(user.Email)).ReturnsAsync(user);
  var req=new LoginRequest(user.Email,correct?"LongPassword!123":"wrong");
  if(status==200) Assert.NotEmpty((await Service().Login(req)).Token); else Assert.Equal(status,(await Assert.ThrowsAsync<CatalogException>(()=>Service().Login(req))).Status);
 }
 [Fact] public async Task UnknownEmailRejected()=>Assert.Equal(401,(await Assert.ThrowsAsync<CatalogException>(()=>Service().Login(new("none@example.test","LongPassword!123")))).Status);
}
