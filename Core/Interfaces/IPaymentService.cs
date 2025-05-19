using Core.Entites;

namespace Core.Interfaces
{
	public interface IPaymentService
	{
		Task<ShoppingCart?> CreateOrUpdatePaymentIntent(string cartId);
	}
}
