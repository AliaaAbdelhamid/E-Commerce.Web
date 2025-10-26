
using Persistence.Identity;

namespace Persistence
{
	public static class InfrastructureServicesRegistration
	{
		public static IServiceCollection AddInfrastructureServices(this IServiceCollection services , IConfiguration configuration)
		{
			services.AddIdentityCore<ApplicationUser>()
				    .AddRoles<IdentityRole>()
				    .AddEntityFrameworkStores<StoreIdentityDbContext>();
					
			services.AddDbContext<StoreIdentityDbContext>(Options =>
			{
				Options.UseSqlServer(configuration.GetConnectionString("IdentityConnection"));
			});

			services.AddDbContext<StoreDbContext>(Options =>
			{
				Options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
			});
			services.AddScoped<IDataSeeding, DataSeeding>();
			services.AddScoped<IUnitOfWork, UnitOfWork>();
			services.AddScoped<IBasketRepository, BasketRepository>();
			services.AddScoped<ICacheRepository, CacheRepository>();
			services.AddSingleton<IConnectionMultiplexer>((_) =>
			{
				return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
			});

			return services;
		}
	}
}
