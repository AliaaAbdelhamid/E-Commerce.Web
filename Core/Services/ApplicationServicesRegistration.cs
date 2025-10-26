using AutoMapper;
using DomainLayer.Contracts;
using Microsoft.Extensions.DependencyInjection;
using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
   public static  class ApplicationServicesRegistration
	{
		public static IServiceCollection AddApplicationServices(this IServiceCollection services)
		{
			services.AddAutoMapper(typeof(Services.AssemblyReference).Assembly);


			services.AddScoped<IServiceManager, ServiceManagerWithFactoryDelegate>();
			services.AddScoped<IProductService, ProductService>();
			services.AddScoped<IAuthenticationService, AuthenticationService>();
			services.AddScoped<IBasketService, BasketService>();
			services.AddScoped<IOrderService, OrderService>();
			services.AddScoped<ICacheService, CacheService>();
			services.AddScoped<IPaymentService, PaymentService>();

			services.AddScoped<Func<IProductService>>(
				Provider => () => Provider.GetRequiredService<IProductService>());
			services.AddScoped<Func<IAuthenticationService>>(
				Provider => () => Provider.GetRequiredService<IAuthenticationService>());
			services.AddScoped<Func<IBasketService>>(
				Provider => () => Provider.GetRequiredService<IBasketService>());
			services.AddScoped<Func<IOrderService>>(
				Provider => () => Provider.GetRequiredService<IOrderService>());
			services.AddScoped<Func<IPaymentService>>(
			Provider => () => Provider.GetRequiredService<IPaymentService>());

			return services;
		}
	}
}
