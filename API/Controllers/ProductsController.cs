using Core.Entites;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]

	public class ProductsController(StoreContext context) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Product>>> GetPrdoucts()
		{
			return await context.Products.ToListAsync();
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<Product>> GetPrdouct(int id)
		{
			var product = await context.Products.FindAsync(id);
			if (product == null) return NotFound();
			return product;
		}
		[HttpPost]
		public async Task<ActionResult<Product>> CreatePrdouct(Product product)
		{
			await context.Products.AddAsync(product);
			await context.SaveChangesAsync();
			return product;
		}
		[HttpPut("{id:int}")]
		public async Task<ActionResult> UpdatePrdouct(int id, Product product)
		{
			if (id != product.Id || !ProductExists(id)) return BadRequest();

			context.Entry(product).State = EntityState.Modified;

			await context.SaveChangesAsync();
			return NoContent();
		}

		[HttpDelete("{id:int}")]
		public async Task<ActionResult> DeletePrdouct(int id)
		{
			if (!ProductExists(id)) return BadRequest();
			var product = await context.Products.FindAsync(id);
			if (product == null) return NotFound();

			context.Remove(product);
			await context.SaveChangesAsync();
			return NoContent();
		}
		private bool ProductExists(int id)
		{
			return context.Products.Any(x => x.Id == id);
		}

	}
}
