using DomainLayer.Models.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
    class PaymentIntentSpec :BaseSpecifications<Order , Guid>
    {
		public PaymentIntentSpec(string PaymentIntentId):base(O=>O.PaymentIntentId == PaymentIntentId)
		{
			
		}
	}
}
