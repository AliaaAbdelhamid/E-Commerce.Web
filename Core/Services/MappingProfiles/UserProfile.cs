using AutoMapper;
using DomainLayer.Models.IdentityModule;
using Shared.DataTransferObjects.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    class UserProfile : Profile
    {
		public UserProfile()
		{
			CreateMap<Address, AddressDTo>().ReverseMap();
		}
	}
}
