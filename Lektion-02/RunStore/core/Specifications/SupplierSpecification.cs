using Core.Entities;
using Core.Specifications;

namespace core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification(int id) : base(c => c.Id == id) { }
}
