using AutoMapper;
using DomainLayer.Models.OrderModule;
using Shared.DataTransferObjects.Identity;
using Shared.DataTransferObjects.OrderDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    internal class OrderProfile : Profile
    {
		public OrderProfile()
		{
			CreateMap<OrderAddress, AddressDTo>().ReverseMap();

			CreateMap<OrderItem, OrderItemDTo>()
				.ForMember(D => D.ProductName, O => O.MapFrom(S => S.Product.ProductName))
				.ForMember(D => D.ProductId, O => O.MapFrom(S => S.Product.ProductId))
				.ForMember(D => D.ProductId, O => O.MapFrom(S => S.Product.ProductId))
				.ForMember(D => D.PictureUrl, O => O.MapFrom<OrderItemPictureUrlResolver>());

			CreateMap<Order, OrderToReturnDTo>()
				.ForMember(D=>D.DeliveryMethod , O=>O.MapFrom(S=>S.DeliveryMethod.ShortName))
				.ForMember(D=>D.deliveryCost , O=>O.MapFrom(S=>S.DeliveryMethod.Cost));

			CreateMap<DeliveryMethod, DeliveryMethodDTo>();
		}
	}
}
