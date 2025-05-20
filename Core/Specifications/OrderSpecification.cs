using Core.Entites.OrderAggregate;

namespace Core.Specifications
{
	public class OrderSpecification : BaseSpecification<Order>
	{
		public OrderSpecification(string email) : base(x => x.BuyerEmail == email)
		{
			AddInclude(x => x.OrderItems);
			AddInclude(x => x.DeliveryMethod);
			AddOrderByDescending(x => x.OrderDate);
		}
		public OrderSpecification(string email, int id) : base(x => x.BuyerEmail == email && x.Id == id)
		{
			AddInclude("OrderItems");
			AddInclude("DeliveryMethod");
			//we can use the same function with expression as in the above ctor but just for test more way to excute
		}
	}
}
