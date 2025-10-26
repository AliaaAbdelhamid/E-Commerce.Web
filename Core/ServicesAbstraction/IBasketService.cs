using Shared.DataTransferObjects.BasketDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
    public interface IBasketService
    {
        Task<BasketDTo> GetBasketAsync(string id);
        Task<BasketDTo> CreateOrUpdateBasketAsync(BasketDTo id);
        Task<bool> DeleteBasketAsync(string id);
    }
}
