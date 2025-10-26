using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.ProductModule;
using Services.Specifications;
using ServicesAbstraction;
using Shared;
using Shared.DataTransferObjects.ProductsDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
	public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
	{
		public async Task<IEnumerable<BrandDTo>> GetAllBrandsAsync()
		{
			var AllBrands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
			var AllBrandsDto = _mapper.Map<IEnumerable<ProductBrand>, IEnumerable<BrandDTo>>(AllBrands);
			return AllBrandsDto;
		}

		public async Task<PaginatedResult<ProductDTo>> GetAllProductsAsync(ProductQueryParams queryParams)
		{
			var Repo = _unitOfWork.GetRepository<Product, int>();
			var Specifications = new ProductWithBrandAndTypeSpecifications(queryParams);

			var AllProducts = await Repo.GetAllAsync(Specifications);
			var Data = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductDTo>>(AllProducts);
			var ProductCount = Data.Count();
			var CountSpec = new ProductCountSpecifications(queryParams);
			var TotalCount = await Repo.CountAsync(CountSpec);
			return new PaginatedResult<ProductDTo>(queryParams.pageNumber, ProductCount, TotalCount, Data);
		}

		public async Task<IEnumerable<TypeDTo>> GetAllTypesAsync()
		{
			var Repo = _unitOfWork.GetRepository<ProductType, int>();
			var AllTypes = await Repo.GetAllAsync();
			var AllTypesDto = _mapper.Map<IEnumerable<ProductType>, IEnumerable<TypeDTo>>(AllTypes);
			return AllTypesDto;
		}

		public async Task<ProductDTo> GetProductAsync(int id)
		{
			var Specifications = new ProductWithBrandAndTypeSpecifications(id);
			var Product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Specifications);
			if(Product is null)
			{
				throw new ProductNotFoundException(id);
			}
			var ProductDto = _mapper.Map<Product, ProductDTo>(Product);
			return ProductDto;
		}
	}
}
