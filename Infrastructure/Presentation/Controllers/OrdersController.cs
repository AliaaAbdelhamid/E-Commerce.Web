using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.DataTransferObjects.OrderDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{

	public class OrdersController(IServiceManager serviceManager) : ApiBaseController
	{
		// Create Order 
		[Authorize]
		[HttpPost]
		public async Task<ActionResult<OrderToReturnDTo>> CreateOrder(OrderDto orderDto)
		{
			var Order = await serviceManager.OrderService.CreateOrder(orderDto, GetEmailFromToken());
			return Ok(Order);
		}
		[AllowAnonymous]
		[HttpGet("deliveryMethods")]
		public async Task<ActionResult<IEnumerable<DeliveryMethodDTo>>> GetDeliveryMethods()
		{
			var DMs = await serviceManager.OrderService.GetAllDeliveryMethodAsync();
			return Ok(DMs);
		}
		[Authorize]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<OrderToReturnDTo>>> GetAllOrders()
		{
			var Orders = await serviceManager.OrderService.GetAllOrdersAsync(GetEmailFromToken());
			return Ok(Orders);
		}
		[Authorize]
		[HttpGet("{id:guid}")]
		public async Task<ActionResult<OrderToReturnDTo>> GetOrderById(Guid id)
		{
			var Order = await serviceManager.OrderService.GetOrderByIdAsync(id);
			return Ok(Order);
		}
	}
}
