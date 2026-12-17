using Core.Entities;

namespace Core.Specifications;

public class CustomerSpecification : BaseSpecification<Customer>
{
    public CustomerSpecification()
    {
        AddInclude("Addresses.PostalCode.City");
    }

    public CustomerSpecification(int id) : base(c => c.Id == id)
    {
        AddInclude("Addresses.PostalCode.City");
    }
}
