namespace ECommerce.API.DTOs;
public sealed class CatalogQuery {
 public string? Keyword {get;set;}
 public int? CategoryId {get;set;}
 public decimal? MinPrice {get;set;}
 public decimal? MaxPrice {get;set;}
 public string Sort {get;set;}="nameAsc";
 public int Page {get;set;}=1;
 public int PageSize {get;set;}=6;
}
public record CatalogPage(List<ECommerce.API.Services.ProductDto> Items,int Total,int Page,int PageSize);
