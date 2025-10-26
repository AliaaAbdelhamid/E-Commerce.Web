using AutoMapper;
using DomainLayer.Models.ProductModule;
using Microsoft.Extensions.Configuration;
using Shared.DataTransferObjects.ProductsDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
	class PictureUrlResolver : IValueResolver<Product, ProductDTo, string>
	{
		private readonly IConfiguration _configuration;

		public PictureUrlResolver(IConfiguration configuration)
		{
			this._configuration = configuration;
		}
		public string Resolve(Product source, ProductDTo destination, string destMember, ResolutionContext context)
		{
			if (string.IsNullOrEmpty(source.PictureUrl))
				return string.Empty;

			var Url = $"{_configuration.GetSection("Urls")["BaseUrl"]}{source.PictureUrl}";
			return Url;
		}
	}
}
