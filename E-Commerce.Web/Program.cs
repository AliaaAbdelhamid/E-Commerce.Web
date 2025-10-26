using DomainLayer.Models.IdentityModule;
using E_Commerce.Web.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Persistence;
using Persistence.Identity;
using Services;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text.Json;


namespace E_Commerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
			builder.Services.AddCors(Options=>
			{
				Options.AddPolicy("AllowAll" , builder =>
				{
					builder.AllowAnyHeader();
					builder.AllowAnyMethod();
					builder.AllowAnyOrigin();
				});
			});
			builder.Services.AddSwaggerServices();
			builder.Services.AddInfrastructureServices(builder.Configuration);
			builder.Services.AddApplicationServices();
			builder.Services.AddWebApplicationServices(builder.Configuration);
			

			var app = builder.Build();


			await app.SeedDatabaseAsync();

			// Configure the HTTP request pipeline.

			app.UseCustomExceptionMiddleWare();
			if (app.Environment.IsDevelopment())
			{
				app.UseSwagger();
				app.UseSwaggerUI(Options =>
				{
					Options.ConfigObject = new ConfigObject() 
					{
						DisplayRequestDuration = true
					}; //  Configures the behavior of Swagger UI

					Options.DocumentTitle = "My E-Commerce API"; // Sets the title of the HTML page that Swagger UI renders

					Options.DocExpansion(DocExpansion.None);
					Options.EnableFilter();
					Options.EnablePersistAuthorization();
				});
			}
            app.UseHttpsRedirection();
			app.UseStaticFiles();
			app.UseCors("AllowAll");
			app.UseAuthentication();
			app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
