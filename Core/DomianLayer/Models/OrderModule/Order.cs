using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models.OrderModule
{
	public class Order : BaseEntity<Guid>
	{
		public Order()
		{
			
		}
		public Order(string userEmail, ICollection<OrderItem> items, OrderAddress address, DeliveryMethod deliveryMethod, decimal subTotal, string paymentIntentId)
		{
			buyerEmail = userEmail;
			Items = items;
			shipToAddress = address;
			DeliveryMethod = deliveryMethod;

			SubTotal = subTotal;
			PaymentIntentId = paymentIntentId;
		}

		public string buyerEmail { get; set; } = default!;
		public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
		public ICollection<OrderItem> Items { get; set; } = [];
		public OrderAddress shipToAddress { get; set; } = default!;
		public DeliveryMethod DeliveryMethod { get; set; } = default!;
		public int DeliveryMethodId { get; set; }
		public OrderStatus status { get; set; }
		public decimal SubTotal { get; set; }

		//[NotMapped]
		//public decimal Total { get => SubTotal + DeliveryMethod.Cost; }
		public decimal GetTotal() => SubTotal + DeliveryMethod.Cost;
		public string PaymentIntentId { get; set; } = default!;
	}
}
