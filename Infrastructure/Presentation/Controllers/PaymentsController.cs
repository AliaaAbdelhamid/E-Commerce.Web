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
    public class PaymentsController(IServiceManager serviceManager) :ApiBaseController
    {

        [HttpPost("{BasketId}")]
		public async Task<ActionResult<BasketDTo>> CreateORUpdate(string BasketId)
		{
			var Basket = await serviceManager.PaymentService.CreateOrUpdatePaymentIntent(BasketId);
			return Ok(Basket);

		}
	}
}
