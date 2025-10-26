using Microsoft.AspNetCore.Mvc;
using ServicesAbstraction;
using Shared.DataTransferObjects.BasketDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class BasketsController(IServiceManager serviceManager) : ControllerBase
	{
		[HttpGet]
		public async Task<ActionResult<BasketDTo>> GetBasket(string id)
		{
			var Basket = await serviceManager.BasketService.GetBasketAsync(id);
			return Ok(Basket);
		}


		[HttpPost]
		public async Task<ActionResult<BasketDTo>> CreateOrUpdateBasket(BasketDTo basket)
		{
			var Basket = await serviceManager.BasketService.CreateOrUpdateBasketAsync(basket);
			return Ok(Basket);
		}

		[HttpDelete("{id}")]
		public async Task<ActionResult<bool>> DeleteBasket(string id)
		{
			var Result = await serviceManager.BasketService.DeleteBasketAsync(id);
			return Ok(Result);
		}

	}

}
