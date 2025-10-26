using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.BasketModule;
using ServicesAbstraction;
using Shared.DataTransferObjects.BasketDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
	class BasketService(IBasketRepository basketRepository , IMapper mapper) : IBasketService
	{
		public async Task<BasketDTo> CreateOrUpdateBasketAsync(BasketDTo basket)
		{
			var CustomerBasket = mapper.Map<BasketDTo, CustomerBasket>(basket);
			var CreatedOrUpdatedBasket = await  basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
			if (CreatedOrUpdatedBasket is not null)
				return await GetBasketAsync(basket.Id);
			else
				throw new Exception("Can not Update Basket Now try again Later");
		}

		public async Task<bool> DeleteBasketAsync(string id) => await basketRepository.DeleteBasketAsync(id);

		public async Task<BasketDTo> GetBasketAsync(string id)
		{
			var Basket = await basketRepository.GetBasketAsync(id);
			if (Basket is not null)
				return mapper.Map<CustomerBasket, BasketDTo>(Basket);
			else
				throw new BasketNotFoundException(id);
		}
	}
}
