using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.OrderModule;
using Microsoft.Extensions.Configuration;
using ServicesAbstraction;
using Shared.DataTransferObjects.BasketDTos;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product = DomainLayer.Models.ProductModule.Product;
namespace Services
{
	public class PaymentService(IBasketRepository basketRepository ,
		IUnitOfWork unitOfWork  ,
		IConfiguration configuration ,
		IMapper mapper) : IPaymentService
	{
		public async Task<BasketDTo> CreateOrUpdatePaymentIntent(string BasketId)
		{
			StripeConfiguration.ApiKey = configuration["Stripe:SecretKey"];
			var Basket = await basketRepository.GetBasketAsync(BasketId) ?? throw new BasketNotFoundException(BasketId);

			var ProductRepo = unitOfWork.GetRepository<Product, int>();
			foreach (var item in Basket.Items)
			{
				var Product = await ProductRepo.GetByIdAsync(item.Id) ?? throw new ProductNotFoundException(item.Id);
				item.Price = Product.Price;
			}

			ArgumentNullException.ThrowIfNull(Basket.deliveryMethodId);
			var DeliveryMethod = await unitOfWork.GetRepository<DeliveryMethod, int>().GetByIdAsync(Basket.deliveryMethodId.Value)
				?? throw new DeliveryMethodIdNotFoundException(Basket.deliveryMethodId.Value);

			Basket.shippingPrice = DeliveryMethod.Cost;
			var Amount = (long)(Basket.Items.Sum(Item => Item.Quantity * Item.Price) + DeliveryMethod.Cost) * 100;
			var Service = new PaymentIntentService();
			if (Basket.paymentIntentId is not null) // Updated
			{
				var Options = new PaymentIntentUpdateOptions() { Amount = Amount };
				await Service.UpdateAsync(Basket.paymentIntentId, Options);
			}
			else // Create 
			{

				var Options = new PaymentIntentCreateOptions()
				{ Amount = Amount, Currency = "USD", PaymentMethodTypes = ["card"] };
				var PaymentIntent = await Service.CreateAsync(Options);
				Basket.paymentIntentId = PaymentIntent.Id;
				Basket.clientSecret = PaymentIntent.ClientSecret;
			}

			await basketRepository.CreateOrUpdateBasketAsync(Basket);
			return mapper.Map<BasketDTo>(Basket);
		}
	}
}
