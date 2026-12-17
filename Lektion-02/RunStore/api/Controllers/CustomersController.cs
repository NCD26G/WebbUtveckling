using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(IGenericRepository<Customer> repo) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> ListAllCustomers()
    {
        var spec = new CustomerSpecification();
        var customers = await repo.ListAsync(spec);
        return Ok(customers.Select(c => new
        {
            c.FirstName,
            c.LastName,
            c.Email,
            Phone = c.Phone ?? "Saknas"
        }));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult> FindCustomer(int id)
    {
        var customer = await repo.FindByIdAsync(new CustomerSpecification(id));

        if (customer is null)
        {
            return NotFound();
        }

        var toReturn = new
        {
            customer.FirstName,
            customer.LastName,
            customer.Email,
            Phone = customer.Phone ?? "Saknas"
        };
        return Ok(toReturn);
    }
}
