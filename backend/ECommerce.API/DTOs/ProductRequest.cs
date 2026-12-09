using System.ComponentModel.DataAnnotations;
namespace ECommerce.API.DTOs;
public class ProductRequest {
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [StringLength(500)] public string Description { get; set; } = "";
    [Range(typeof(decimal), "0", "9999999999999999.99")] public decimal Price { get; set; }
    [Range(0, int.MaxValue)] public int Stock { get; set; }
    [Range(1, int.MaxValue)] public int CategoryId { get; set; }
    public bool IsActive { get; set; } = true;
}
