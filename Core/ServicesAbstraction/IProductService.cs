using Shared;
using Shared.DataTransferObjects.ProductsDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstraction
{
	public interface IProductService
	{
		Task<PaginatedResult<ProductDTo>> GetAllProductsAsync(ProductQueryParams queryParams);
		Task<ProductDTo> GetProductAsync(int id);
		Task<IEnumerable<BrandDTo>> GetAllBrandsAsync();
		Task<IEnumerable<TypeDTo>> GetAllTypesAsync();
	}
}
