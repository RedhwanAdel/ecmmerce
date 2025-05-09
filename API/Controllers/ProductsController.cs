using Core.Entites;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]

	public class ProductsController(IProductRepository productRepository) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Product>>> GetPrdoucts(string? brand, string? type, string? sort)
		{
			return Ok(await productRepository.GetProductsAsync(brand, type, sort));
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<Product>> GetPrdouct(int id)
		{
			var product = await productRepository.GetProductByIdAsync(id);
			if (product == null) return NotFound();
			return product;
		}
		[HttpPost]
		public async Task<ActionResult<Product>> CreatePrdouct(Product product)
		{
			productRepository.AddProduct(product);
			if (await productRepository.SaveChangesAsync())
				return CreatedAtAction("GetPrdouct", new { Id = product.Id }, product);
			return BadRequest("cant created");
		}

		[HttpGet("brands")]
		public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
		{
			return Ok(await productRepository.GetBrandsAsync());
		}

		[HttpGet("types")]
		public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
		{
			return Ok(await productRepository.GetTypesAsync());
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdatePrdouct(int id, Product product)
		{
			if (id != product.Id || !ProductExists(id)) return BadRequest();

			productRepository.UpdateProduct(product);

			if (await productRepository.SaveChangesAsync())
				return NoContent();
			return BadRequest("cant  update");
		}

		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeletePrdouct(int id)
		{
			if (!ProductExists(id)) return BadRequest();
			var product = await productRepository.GetProductByIdAsync(id);
			if (product == null) return NotFound();

			productRepository.DeleteProduct(product);
			if (await productRepository.SaveChangesAsync())
				return NoContent();
			return BadRequest("cant  delet");
		}
		private bool ProductExists(int id)
		{
			return productRepository.ProductExists(id);
		}

	}
}
