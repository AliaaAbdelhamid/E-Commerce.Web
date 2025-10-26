using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Exceptions
{
    public sealed class DeliveryMethodIdNotFoundException(int id) : NotFoundException($"Can not Find Delivery Method With Id  = {id}")
    {
    }
}
