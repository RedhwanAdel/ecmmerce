using Core.Entites;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]

	public class ProductsController(IGenericRepository<Product> repo) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Product>>> GetPrdoucts(string? brand, string? type, string? sort)
		{
			var spec = new ProductFilterSpecification(brand, type, sort);
			return Ok(await repo.ListAsync(spec));
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<Product>> GetPrdouct(int id)
		{
			var product = await repo.GetByIdAsync(id);
			if (product == null) return NotFound();
			return product;
		}
		[HttpPost]
		public async Task<ActionResult<Product>> CreatePrdouct(Product product)
		{
			repo.Add(product);
			if (await repo.SaveAllAsync())
				return CreatedAtAction("GetPrdouct", new { Id = product.Id }, product);
			return BadRequest("cant created");
		}

		[HttpGet("brands")]
		public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
		{
			var spec = new BrandListSpecification();

			return Ok(await repo.ListAsync(spec));
		}

		[HttpGet("types")]
		public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
		{
			var spec = new TypeListSpecification();

			return Ok(await repo.ListAsync(spec));
		}

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdatePrdouct(int id, Product product)
		{
			if (id != product.Id || !ProductExists(id)) return BadRequest();

			repo.Update(product);

			if (await repo.SaveAllAsync())
				return NoContent();
			return BadRequest("cant  update");
		}

		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeletePrdouct(int id)
		{
			if (!ProductExists(id)) return BadRequest();
			var product = await repo.GetByIdAsync(id);
			if (product == null) return NotFound();

			repo.Remove(product);
			if (await repo.SaveAllAsync())
				return NoContent();
			return BadRequest("cant  delet");
		}
		private bool ProductExists(int id)
		{
			return repo.Exists(id);
		}

	}
}
