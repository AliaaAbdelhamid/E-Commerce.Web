using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.OrderModule;
using DomainLayer.Models.ProductModule;
using Services.Specifications;
using ServicesAbstraction;
using Shared.DataTransferObjects.OrderDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
	public class OrderService(IMapper mapper , IUnitOfWork unitOfWork , IBasketRepository basketRepository) : IOrderService
	{
		public async Task<OrderToReturnDTo> CreateOrder(OrderDto orderDto, string email)
		{
			var basket = await basketRepository.GetBasketAsync(orderDto.BasketId) ?? throw new BasketNotFoundException(orderDto.BasketId);

			ArgumentNullException.ThrowIfNull(basket.paymentIntentId);
			var OrderRepo = unitOfWork.GetRepository<Order, Guid>();
			var PaymentSepc = new PaymentIntentSpec(basket.paymentIntentId);
			var ExistingOrder = await OrderRepo.GetByIdAsync(PaymentSepc);
			if (ExistingOrder is not null) OrderRepo.Remove(ExistingOrder);
			List<OrderItem> orderItems = [];
			var ProductRepo = unitOfWork.GetRepository<Product, int>();
			foreach (var item in basket.Items)
			{
				var Product = await ProductRepo.GetByIdAsync(item.Id) ?? throw new ProductNotFoundException(item.Id);
				orderItems.Add(CreateOrderItem(item, Product));
			}
			var OrderAddress = mapper.Map<OrderAddress>(orderDto.shipToAddress);
			var DeliveryMethod = await unitOfWork.GetRepository<DeliveryMethod ,int>().GetByIdAsync(orderDto.DeliveryMethodId) 
				?? throw new DeliveryMethodIdNotFoundException(orderDto.DeliveryMethodId);
			var SubTotal = orderItems.Sum(X => X.Quantity * X.Price);
			var order = new Order(email, orderItems, OrderAddress, DeliveryMethod, SubTotal , basket.paymentIntentId);
			 await OrderRepo.AddAsync(order);
			await unitOfWork.SaveChangesAsync();

			return mapper.Map<Order, OrderToReturnDTo>(order);
		}

		private static OrderItem CreateOrderItem(DomainLayer.Models.BasketModule.BasketItem item, Product Product)
		{
			return new OrderItem()
			{
				Price = Product.Price,
				Product = new ProductItemOrdered() { PictureUrl = Product.PictureUrl, ProductName = Product.Name },
				Quantity = item.Quantity
			};
		}

		public async Task<IEnumerable<DeliveryMethodDTo>> GetAllDeliveryMethodAsync()
		{
			var DM =  await unitOfWork.GetRepository<DeliveryMethod, int>().GetAllAsync();

			return mapper.Map<IEnumerable<DeliveryMethod>, IEnumerable<DeliveryMethodDTo>>(DM);
		}

		public async Task<IEnumerable<OrderToReturnDTo>> GetAllOrdersAsync(string Email)
		{
			var Spec = new OrderSpecifications(Email);
			var Orders = await unitOfWork.GetRepository<Order, Guid>().GetAllAsync(Spec);
			return mapper.Map<IEnumerable<Order>, IEnumerable<OrderToReturnDTo>>(Orders);

		}

		public async Task<OrderToReturnDTo> GetOrderByIdAsync(Guid id)
		{
			var Spec = new OrderSpecifications(id);
			var Order = await unitOfWork.GetRepository<Order, Guid>().GetByIdAsync(Spec);
			return mapper.Map<Order, OrderToReturnDTo>(Order);
		}
	}
}
