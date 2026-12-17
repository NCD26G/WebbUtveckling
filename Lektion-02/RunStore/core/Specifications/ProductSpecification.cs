using Core.Entities;

namespace Core.Specifications;

public class ProductSpecification : BaseSpecification<Product>
{
    public ProductSpecification(int id) : base(c => c.Id == id)
    {
        AddInclude(c => c.Supplier!);
    }

    public ProductSpecification(string? sort)
    {
        switch (sort)
        {
            case "priceAsc":
                AddOrderByAscending(c => c.Price);
                break;
            case "priceDesc":
                AddOrderByDescending(c => c.Price);
                break;
            default:
                AddOrderByAscending(c => c.Name);
                break;
        }

        AddInclude(c => c.Supplier!);
    }

    public ProductSpecification(string? searchValue, string? sort) : base(c =>
        string.IsNullOrWhiteSpace(searchValue) || c.Name.ToLower().Contains(searchValue.ToLower())
    )
    {
        switch (sort)
        {
            case "priceAsc":
                AddOrderByAscending(c => c.Price);
                break;
            case "priceDesc":
                AddOrderByDescending(c => c.Price);
                break;
            default:
                AddOrderByAscending(c => c.Name);
                break;
        }

        AddInclude(c => c.Supplier!);
    }
}
