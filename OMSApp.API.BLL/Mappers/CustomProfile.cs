using AutoMapper;
using OMSApp.API.BLL.Dtos;
using OMSApp.API.DAL.Entities;

namespace OMSApp.API.BLL.Mappers
{
    public class CustomProfile : Profile
    {
        public CustomProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();

            // TotalAmount/ItemCount Order entity-də yoxdur (hesablanmış sahələrdir) —
            // AutoMapper-ə bunları görməzdən gəlməyi deyirik, service-də manual təyin olunur.
            CreateMap<Order, OrderListItemDto>()
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.ItemCount, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<Order, OrderDetailDto>()
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.Items, opt => opt.Ignore())
                .ReverseMap();

            CreateMap<OrderItem, OrderItemDto>().ReverseMap();
            CreateMap<CreateOrderDto, Order>().ReverseMap();
            CreateMap<CreateOrderItemDto, OrderItem>().ReverseMap();
        }
    }
}
