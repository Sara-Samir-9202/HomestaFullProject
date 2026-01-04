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
             .ForMember(d => d.ProductName, opt => opt.MapFrom(s => s.Product.Name))
             .ForMember(d => d.ProductColor, opt => opt.MapFrom(s => s.Product.Colors))
              .ForMember(d => d.ProductImage, opt => opt.MapFrom(s =>
              s.Product.ProductImage != null && s.Product.ProductImage.Any()
              ? s.Product.ProductImage.FirstOrDefault().ImageUrl
              : string.Empty));

            CreateMap<Domain.Entities.Product, ProductDTO>()
                .ForMember(dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.Colors,
                    opt => opt.MapFrom(src =>
                        src.Colors.Select(c => c.Color).ToList()
                    ));
            CreateMap<CreateProductDTO, Domain.Entities.Product>()
                .ForMember(dest => dest.ProductId,
                    opt => opt.Ignore()) // 🔥 IMPORTANT
                .ForMember(dest => dest.Colors,
                    opt => opt.Ignore()); // handled manually



            // Orders by store mapping
            CreateMap<Domain.Entities.Order, OrderResponseDto>()
           .ForMember(dest => dest.Items,
               opt => opt.MapFrom(src => src.OrderItems));

            CreateMap<OrderItem, OrderItemResponseDto>()
                .ForMember(dest => dest.ProductId,
                    opt => opt.MapFrom(src => src.ProductId))
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price,
                    opt => opt.MapFrom(src => src.UnitPrice))
                .ForMember(dest => dest.Quantity,
                    opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.StoreId,
                    opt => opt.MapFrom(src => src.Product.StoreId))
                .ForMember(dest => dest.StoreName,
                    opt => opt.MapFrom(src => src.Product.Store.Name));
        }
    }
}
