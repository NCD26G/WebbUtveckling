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
    public partial ListProductsDto ToListDto(Product source);
}
