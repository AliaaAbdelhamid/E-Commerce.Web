using DomainLayer.Models.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Specifications
{
	class ProductCountSpecifications : BaseSpecifications<Product, int>
	{
		public ProductCountSpecifications(ProductQueryParams queryParams)
			: base(P => (!queryParams.BrandId.HasValue || P.BrandId == queryParams.BrandId)
			&& (!queryParams.TypeId.HasValue || P.TypeId == queryParams.TypeId)
			&& (string.IsNullOrWhiteSpace(queryParams.search) || P.Name.ToLower().Contains(queryParams.search)))
		{
		}
	}
}
