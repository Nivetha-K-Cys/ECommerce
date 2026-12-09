namespace ECommerce.API.Services;
public class CatalogException(int status, string message) : Exception(message) { public int Status { get; } = status; }
