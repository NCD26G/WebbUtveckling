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
                return CreatedAtAction(nameof(FindProduct), new { id = product.Id }, mapper.ToDetails(product));
            }

            return StatusCode(500);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduct(int id, UpdateProductDto productDto)
        {
            var product = await repo.FindByIdAsync(new ProductSpecification(id));
            if (product is null) return NotFound("Hittade inte produkten");

            var supplier = await supplierRepo.FindByIdAsync(
                new SupplierSpecification(productDto.SupplierId));

            if (supplier is null) return NotFound("Leverantören kunde inte hittas");

            mapper.ToUpdate(productDto, product);
            product.Supplier = supplier;

            repo.Update(product);

            if (await repo.SaveAllAsync())
            {
                return NoContent();
            }

            return StatusCode(500);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await repo.FindByIdAsync(new ProductSpecification(id));

            if (product is not null)
            {
                repo.Delete(product);
                if (await repo.SaveAllAsync())
                {
                    return NoContent();
                }
                else
                {
                    return StatusCode(500);
                }
            }

            return NoContent();
        }
    }
}
