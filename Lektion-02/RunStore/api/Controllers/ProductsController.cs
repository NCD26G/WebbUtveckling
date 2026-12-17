using api.Mappings;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IGenericRepository<Product> repo, ProductMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> ListAllProducts()
        {
            var products = await repo.ListAsync(new ProductSpecification(null));
            return Ok(products.Select(mapper.ToListDto).ToList());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ListAllProducts(int id)
        {
            // var products = await repo.ListAllAsync();
            return Ok(new { id = id, message = $"Du skickade in värdet {id}" });
        }
    }
}
