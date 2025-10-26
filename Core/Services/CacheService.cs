using DomainLayer.Contracts;
using ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services
{
	class CacheService(ICacheRepository cacheRepository) : ICacheService
	{
		public async Task<string?> GetAsync(string cacheKey)
		{
			return await cacheRepository.GetAsync(cacheKey);
		}

		public async Task SetAsync(string CacheKey, object CacheValue, TimeSpan TimeToLive)
		{
			var Value = JsonSerializer.Serialize(CacheValue);

			await cacheRepository.SetAsync(CacheKey, Value, TimeToLive);
		}
	}
}
