using Shared.DataTransferObjects.OrderDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
	public interface IOrderService
	{
		//Creating Order Will Take Basket Id , Shipping Address , Delivery Method Id And
		//Return Order Details
		//(Id , UserName , OrderDate , Items , Address , Delivery Method Name , Order Status Value , Sub Total , Total Price  )

		Task<OrderToReturnDTo> CreateOrder(OrderDto orderDto, string email);

		Task<IEnumerable<DeliveryMethodDTo>> GetAllDeliveryMethodAsync();

		Task<IEnumerable<OrderToReturnDTo>> GetAllOrdersAsync(string Email);
		Task<OrderToReturnDTo> GetOrderByIdAsync(Guid id);

	}
}
