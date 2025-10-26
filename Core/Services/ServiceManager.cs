using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
	public class ServiceManager(IUnitOfWork unitOfWork, 
		IMapper mapper,
		IBasketRepository basketRepository ,
		UserManager<ApplicationUser> userManager ,
		IConfiguration configuration) 
	{
		private readonly Lazy<IProductService> _LazyProductService = new Lazy<IProductService>(()=> new ProductService(unitOfWork , mapper));
		private readonly Lazy<IBasketService> _LazyBasketService = new Lazy<IBasketService>(() => new BasketService(basketRepository, mapper));
		private readonly Lazy<IAuthenticationService> _LazyAuthenticationService = new Lazy<IAuthenticationService>
			(() => new AuthenticationService(userManager , configuration , mapper));
		private readonly Lazy<IOrderService> _LazyOrderService = new Lazy<IOrderService>(() => new OrderService( mapper , unitOfWork , basketRepository));
		public IProductService ProductService => _LazyProductService.Value;

		public IBasketService BasketService => _LazyBasketService.Value;

		public IAuthenticationService AuthenticationService => _LazyAuthenticationService.Value;

		public IOrderService OrderService => _LazyOrderService.Value;
	}
}
