namespace api.DTOs.Products;

public class ListProductsDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public decimal Price { get; set; }
    public string? SupplierName { get; set; }
}
