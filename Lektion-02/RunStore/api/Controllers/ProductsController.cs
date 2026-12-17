using api.DTOs.Products;
using api.Mappings;
using core.Specifications;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IGenericRepository<Product> repo, IGenericRepository<Supplier> supplierRepo, ProductMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult> ListAllProducts()
        {
            var products = await repo.ListAsync(new ProductSpecification(null));
            return Ok(products.Select(mapper.ToListDto).ToList());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> FindProduct(int id)
        {
            var spec = new ProductSpecification(id);
            var product = await repo.FindByIdAsync(spec);

            if (product is not null)
                return Ok(mapper.ToDetails(product));

            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> AddProduct(AddProductDto productDto)
        {
            var supplier = await supplierRepo.FindByIdAsync(
                new SupplierSpecification(productDto.SupplierId));

            if (supplier is null) return NotFound("Leverantören kunde inte hittas");

            var product = mapper.ToAdd(productDto);
            product.Supplier = supplier;

            repo.Add(product);

            if (await repo.SaveAllAsync())
            {
                return Ok();
            }

            return StatusCode(500);
        }
    }
}
