using DomainLayer.Contracts;
using E_Commerce.Web.CustomMiddleWares;
using System.Threading.Tasks;

namespace E_Commerce.Web.Extensions
{
	public static class WebApplicationRegistration
	{

		public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication  app)
		{

			using var Scoope = app.Services.CreateScope();
			var DataSeedingObject = Scoope.ServiceProvider.GetRequiredService<IDataSeeding>();

			await DataSeedingObject.DataSeedAsync();
			await DataSeedingObject.IdentityDataSeedAsync();
			return app;
		}

		public static IApplicationBuilder UseCustomExceptionMiddleWare(this IApplicationBuilder app)
		{
			app.UseMiddleware<CustomExceptionHandlerMiddleWare>();

			return app;
		}
	}
}
