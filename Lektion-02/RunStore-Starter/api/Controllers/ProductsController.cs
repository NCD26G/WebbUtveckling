using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IGenericRepository<Product> repo) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> ListAllProducts()
        {
            var products = await repo.ListAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ListAllProducts(int id)
        {
            // var products = await repo.ListAllAsync();
            return Ok(new { id = id, message = $"Du skickade in värdet {id}" });
        }
    }
}
