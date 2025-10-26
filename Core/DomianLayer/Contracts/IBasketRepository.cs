namespace DomainLayer.Contracts
{
   public  interface IBasketRepository
    {
        Task<CustomerBasket?> GetBasketAsync(string id);
        Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket Basket , TimeSpan? timeToLive = null);

        Task<bool> DeleteBasketAsync(string id);

    }
}
