using AutoMapper;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Application.Product.DTOs;
using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Mapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {
            // User Orders mapping
            CreateMap<Domain.Entities.Order, UserOrdersResponseDto>();
           
            // Order details mapping
            CreateMap<Domain.Entities.Order, OrderDetailsResponseDto>()
             .ForMember(d => d.Items, opt => opt.MapFrom(s => s.OrderItems));

            // OrderItems mapping
            CreateMap<OrderItem, OrderItemDetailResponse>()
             .ForMember(d => d.SubTotal, opt => opt.MapFrom(s => s.Quantity * s.UnitPrice))
             .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Product.Name));

            //Product mapping
            CreateMap<Domain.Entities.Product, ProductDTO>().ReverseMap();
        }
    }
}
