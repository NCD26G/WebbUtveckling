using api.DTOs.Products;
using Core.Entities;
using Riok.Mapperly.Abstractions;

namespace api.Mappings;

[Mapper]
public partial class ProductMapper
{
    [MapperIgnoreSource(nameof(source.Description))]
    [MapperIgnoreSource(nameof(source.ImageUrl))]
    [MapperIgnoreSource(nameof(source.SupplierId))]
    // [MapProperty([nameof(Product.Supplier), nameof(Product.Supplier.Name)], nameof(ListProductsDto.SupplierName))]
    public partial ListProductsDto ToListDto(Product source);

    [MapperIgnoreSource(nameof(Product.SupplierId))]
    [MapProperty([nameof(Product.Supplier), nameof(Product.Supplier.Name)], nameof(DetailProductDto.Supplier))]
    public partial DetailProductDto ToDetails(Product source);

    [MapperIgnoreTarget(nameof(Product.Id))]
    [MapperIgnoreTarget(nameof(Product.Supplier))]
    public partial Product ToAdd(AddProductDto source);

    [MapperIgnoreTarget(nameof(Product.Supplier))]
    public partial void ToUpdate(UpdateProductDto source, Product target);
}
