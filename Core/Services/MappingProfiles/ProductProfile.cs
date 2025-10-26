using AutoMapper;
using DomainLayer.Models.ProductModule;
using Shared.DataTransferObjects.ProductsDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
   public class ProductProfile : Profile
    {
		public ProductProfile()
		{
			CreateMap<Product, ProductDTo>() 
				.ForMember(dist => dist.productBrand, Options => Options.MapFrom(src => src.ProductBrand.Name))
				.ForMember(dist => dist.productType, Options => Options.MapFrom(src => src.ProductType.Name))
				.ForMember(dist => dist.productType, Options => Options.MapFrom(src => src.ProductType.Name))
				.ForMember(dist => dist.PictureUrl, Options => Options.MapFrom<PictureUrlResolver>());

			CreateMap<ProductBrand, BrandDTo>();
			CreateMap<ProductType, TypeDTo>();
		}
	}
}
