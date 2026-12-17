namespace api.DTOs.Products;

public class AddProductDto
{
    public required string Description { get; set; }
    public required string ImageUrl { get; set; }
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public int SupplierId { get; set; }
}
