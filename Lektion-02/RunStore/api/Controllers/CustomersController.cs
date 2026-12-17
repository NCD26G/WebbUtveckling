using api.DTOs.Customers;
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
        return Ok(customers.Select(c => new ListCustomersDto
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Email = c.Email,
            Phone = c.Phone ?? "Saknas",
            Address = $"{c.Addresses.First().AddressLine} {c.Addresses.First().PostalCode.Code} {c.Addresses.First().PostalCode.City.Name}"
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

        var toReturn = new DetailCustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            Phone = customer.Phone ?? "Saknas",
            AddressLine = customer.Addresses.First().AddressLine,
            PostalCode = customer.Addresses.First().PostalCode.Code,
            City = customer.Addresses.First().PostalCode.City.Name
        };
        return Ok(toReturn);
    }
}
