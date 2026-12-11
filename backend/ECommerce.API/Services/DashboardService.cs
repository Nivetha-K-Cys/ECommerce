using ECommerce.API.DTOs;
using ECommerce.API.Repositories;
namespace ECommerce.API.Services;
public sealed class DashboardService(IDashboardRepository repo){public Task<DashboardDto> Summary()=>repo.Summary();}
