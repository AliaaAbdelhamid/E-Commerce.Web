using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;
using ServicesAbstraction;
using Shared;
using Shared.DataTransferObjects.ProductsDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
	[ApiController]
	[Route("api/[Controller]")]
	public class ProductsController(IServiceManager _serviceManager) : ControllerBase
	{
		// Get All Products
		[HttpGet] // BaseUrl/api/Products
		[Cache]
		public async Task<ActionResult<PaginatedResult<ProductDTo>>> GetAllProduct([FromQuery]ProductQueryParams queryParams)
		{
			var Products = await _serviceManager.ProductService.GetAllProductsAsync(queryParams);
			return Ok(Products);
		}
		// Get ProductBy Id

		[HttpGet("{id}")]
		public async Task<ActionResult<ProductDTo>> GetProduct(int id)
		{
			var Product = await _serviceManager.ProductService.GetProductAsync(id);
			return Ok(Product);
		}


		// Get All Types
		[HttpGet("types")] // BaseUrl/api/Products/types
		public async Task<ActionResult<IEnumerable<TypeDTo>>> GetAllTypes()
		{
			var Types = await _serviceManager.ProductService.GetAllTypesAsync();
			return Ok(Types);
		}
		// Get All Brands
		[HttpGet("brands")] // BaseUrl/api/Products/brands
		public async Task<ActionResult<IEnumerable<BrandDTo>>> GetAllBrands()
		{
			var Brands = await _serviceManager.ProductService.GetAllBrandsAsync();
			return Ok(Brands);
		}
	}
}
