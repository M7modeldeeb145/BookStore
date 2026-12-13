using AutoMapper;
using BookStore.Application.Dtos;
using BookStore.Domain.Entities;

namespace BookStore.Application
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<CustomerContact, CustomerContactDto>();
            CreateMap<OrderItem, OrderItemDto>();
            CreateMap<Order, OrderDto>()
                .ForMember(d => d.CustomerName, o => o.MapFrom(s => !string.IsNullOrWhiteSpace(s.ShippingFullName) ? s.ShippingFullName : (s.User != null ? s.User.FullName : string.Empty)))
                .ForMember(d => d.CustomerEmail, o => o.MapFrom(s => !string.IsNullOrWhiteSpace(s.CustomerEmail) ? s.CustomerEmail : (s.User != null ? s.User.Email : string.Empty)))
                .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.Items.Sum(i => i.Quantity)))
                .ForMember(d => d.ShippingAddress, o => o.MapFrom(s => new ShippingAddressDto
                {
                    FullName = s.ShippingFullName,
                    PhoneNumber = s.ShippingPhoneNumber,
                    AddressLine = s.ShippingAddressLine,
                    City = s.ShippingCity,
                    Country = s.ShippingCountry,
                    PostalCode = s.ShippingPostalCode
                }));
        }
    }
}
