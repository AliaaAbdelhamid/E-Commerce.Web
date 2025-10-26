using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
	class OrderSpecifications : BaseSpecifications<Order, Guid>
	{
		public OrderSpecifications(string email) : base(O=>O.buyerEmail == email)
		{
			AddInclude(O => O.DeliveryMethod);
			AddInclude(O => O.Items);
			AddOrderByDescending(O => O.OrderDate);
		}
		public OrderSpecifications(Guid id) : base(O => O.Id == id)
		{
			AddInclude(O => O.DeliveryMethod);
			AddInclude(O => O.Items);
		}
	}
}
