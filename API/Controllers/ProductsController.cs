using Core.Entites;
using Core.Interfaces;
using Core.Specifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{


	public class ProductsController(IUnitOfWork unit) : BaseApiController
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Product>>> GetPrdoucts([FromQuery] ProductSpecParams specParams)
		{
			var spec = new ProductFilterSpecification(specParams);

			return await CreatePagedResult(unit.Repository<Product>(), spec, specParams.PageIndex, specParams.PageSize);
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<Product>> GetPrdouct(int id)
		{
			var product = await unit.Repository<Product>().GetByIdAsync(id);
			if (product == null) return NotFound();
			return product;
		}
		[Authorize(Roles = "Admin")]

		[HttpPost]
		public async Task<ActionResult<Product>> CreatePrdouct(Product product)
		{
			unit.Repository<Product>().Add(product);
			if (await unit.Complete())
				return CreatedAtAction("GetPrdouct", new { Id = product.Id }, product);
			return BadRequest("cant created");
		}

		[HttpGet("brands")]
		public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
		{
			var spec = new BrandListSpecification();

			return Ok(await unit.Repository<Product>().ListAsync(spec));
		}

		[HttpGet("types")]
		public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
		{
			var spec = new TypeListSpecification();

			return Ok(await unit.Repository<Product>().ListAsync(spec));
		}
		[Authorize(Roles = "Admin")]

		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdatePrdouct(int id, Product product)
		{
			if (id != product.Id || !ProductExists(id)) return BadRequest();

			unit.Repository<Product>().Update(product);

			if (await unit.Complete())
				return NoContent();
			return BadRequest("cant  update");
		}
		[Authorize(Roles = "Admin")]


		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeletePrdouct(int id)
		{
			if (!ProductExists(id)) return BadRequest();
			var product = await unit.Repository<Product>().GetByIdAsync(id);
			if (product == null) return NotFound();

			unit.Repository<Product>().Remove(product);
			if (await unit.Complete())
				return NoContent();
			return BadRequest("cant  delet");
		}
		private bool ProductExists(int id)
		{
			return unit.Repository<Product>().Exists(id);
		}

	}
}
