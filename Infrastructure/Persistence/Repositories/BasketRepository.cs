namespace Persistence.Repositories
{
	public class BasketRepository(IConnectionMultiplexer connection) : IBasketRepository
	{
		private readonly IDatabase _database = connection.GetDatabase();
		public async Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket Basket, TimeSpan? timeToLive = null)
		{
			var JsonBasket = JsonSerializer.Serialize(Basket);
			var IsCreatedOrUpdated = await  _database.StringSetAsync( Basket.Id ,JsonBasket , timeToLive ?? TimeSpan.FromDays(30));
			if (IsCreatedOrUpdated)
				return await GetBasketAsync(Basket.Id);
			else
				return null;
		}
		public async Task<bool> DeleteBasketAsync(string id) => await _database.KeyDeleteAsync(id);	

		public async Task<CustomerBasket?> GetBasketAsync(string id)
		{
			var Basket = await _database.StringGetAsync(id);
			if (Basket.IsNullOrEmpty)
				return null;
			else
				return JsonSerializer.Deserialize<CustomerBasket>(Basket!);
		}
	}
}
