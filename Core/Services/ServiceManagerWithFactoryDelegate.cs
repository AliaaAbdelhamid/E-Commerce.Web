using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
	public class ServiceManagerWithFactoryDelegate
		(
		Func<IProductService> ProductFactory,
		Func<IOrderService> OrderFactory,
		Func<IAuthenticationService> AuthenticationFactory,
		Func<IBasketService> BasketFactory,
		Func<IPaymentService> PaymentFactory
		) : IServiceManager
	{
		public IProductService ProductService => ProductFactory.Invoke();

		public IBasketService BasketService => BasketFactory.Invoke();

		public IAuthenticationService AuthenticationService => AuthenticationFactory.Invoke();

		public IOrderService OrderService => OrderFactory.Invoke();

		public IPaymentService PaymentService => PaymentFactory.Invoke();
	}
}
