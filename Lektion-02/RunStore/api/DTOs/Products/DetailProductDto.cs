using Core.Entities;

namespace api.DTOs.Products;

public class DetailProductDto
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public string? Supplier { get; set; }
}
