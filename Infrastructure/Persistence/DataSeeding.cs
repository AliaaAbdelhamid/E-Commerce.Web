namespace Persistence
{
	public class DataSeeding(StoreDbContext _dbContext , 
		UserManager<ApplicationUser> _userManager ,
		RoleManager<IdentityRole> _roleManager) : IDataSeeding
	{
		public async Task DataSeedAsync()
		{
			try
			{
				var PendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
				// Production
				if (PendingMigrations.Any())
				{
					await _dbContext.Database.MigrateAsync();
				}
				if (!_dbContext.Set<ProductBrand>().Any())
				{
					// Read Data 
					//var ProductBrandData = await File.ReadAllTextAsync(@"..\Infrastructure\Persistence\Data\DataSeed\brands.json");
					using var ProductBrandDataStream = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\brands.json");
					// Convert To C# Objects
					var ProductBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductBrandDataStream);
					// Save To Db
					if (ProductBrands is not null && ProductBrands.Any())
					{
						await _dbContext.ProductBrands.AddRangeAsync(ProductBrands);
					}
				}
				if (!_dbContext.Set<ProductType>().Any())
				{
					// Read Data 
					using var ProductTypeDataStream = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\types.json");
					// Convert To C# Objects
					var ProductTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypeDataStream);
					// Save To Db
					if (ProductTypes is not null && ProductTypes.Any())
					{
						await _dbContext.ProductTypes.AddRangeAsync(ProductTypes);
					}
				}
				if (!_dbContext.Set<Product>().Any())
				{
					// Read Data 
					using var ProductDataStream = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\products.json");
					// Convert To C# Objects
					var Products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductDataStream);
					// Save To Db
					if (Products is not null && Products.Any())
					{
						await _dbContext.Products.AddRangeAsync(Products);
					}
				}
				if (!_dbContext.Set<DeliveryMethod>().Any())
				{
					// Read Data 
					using var DeliveryMethodDataStream = File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\delivery.json");
					// Convert To C# Objects
					var DeliveryMethods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryMethodDataStream);
					// Save To Db
					if (DeliveryMethods is not null && DeliveryMethods.Any())
					{
						await _dbContext.Set<DeliveryMethod>().AddRangeAsync(DeliveryMethods);
					}
				}
				await _dbContext.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				// Go To Error Page
			}
		}

		public async Task IdentityDataSeedAsync()
		{
			try
			{
				if (!_roleManager.Roles.Any())
				{
					await _roleManager.CreateAsync(new IdentityRole("Admin"));
					await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
				}
				if (!_userManager.Users.Any())
				{
					var User01 = new ApplicationUser
					{ DisplayName = "Mohamed Tarek", Email = "Mohamed@gmai.com", UserName = "MohamedTarek", PhoneNumber = "0123456789" };

					var User02 = new ApplicationUser
					{ DisplayName = "Salma Amr", Email = "Salma@gmai.com", UserName = "SalmaAmr", PhoneNumber = "0123456789" };

					await _userManager.CreateAsync(User01, "P@ssw0rd");
					await _userManager.CreateAsync(User02, "P@ssw0rd");

					await _userManager.AddToRoleAsync(User01, "Admin");
					await _userManager.AddToRoleAsync(User02, "SuperAdmin");
				}
				await _dbContext.SaveChangesAsync();
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex);
			}
		}
	}
}
