using AutoMapper;
using DeliveryApp.Application.Dtos.Users;
using DeliveryApp.Application.UseCases.Users.Commands.CreateUser;
using DeliveryApp.Application.UseCases.Users.Commands.UpdateUser;
using DeliveryApp.Domain.Entities;
using DeliveryApp.Application.Dtos.Restaurants;
using DeliveryApp.Application.Dtos.Deliverers;
using DeliveryApp.Application.UseCases.Restaurants.Commands.CreateRestaurant;
using DeliveryApp.Application.UseCases.Restaurants.Commands.UpdateRestaurant;
using DeliveryApp.Application.UseCases.Deliverers.Commands.CreateDeliverer;
using DeliveryApp.Application.UseCases.Deliverers.Commands.UpdateDeliverer;
using DeliveryApp.Application.UseCases.Registration.RegisterRestaurant;
using DeliveryApp.Application.UseCases.Registration.RegisterDeliverer;
using DeliveryApp.Application.Dtos.Orders;
using DeliveryApp.Application.UseCases.Orders.Commands.CreateOrder;
using DeliveryApp.Application.UseCases.Products.Commands.CreateProduct;
using DeliveryApp.Application.Dtos.Products;
using DeliveryApp.Application.UseCases.Products.Commands.UpdateProduct;

namespace DeliveryApp.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<CreateUserRequest, CreateUserCommand>();
        CreateMap<User, UserResponse>();

        CreateMap<UpdateUserRequest, UpdateUserCommand>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Restaurants
        CreateMap<CreateRestaurantRequest, CreateRestaurantCommand>();
        CreateMap<UpdateRestaurantRequest, UpdateRestaurantCommand>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<Restaurant, RestaurantResponse>();

        // Deliverers
        CreateMap<CreateDelivererRequest, CreateDelivererCommand>();
        CreateMap<UpdateDelivererRequest, UpdateDelivererCommand>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<Deliverer, DelivererResponse>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.User.Name));

        // Registration - Restaurante
        // Forçamos o uso do construtor para evitar o erro de '0 args'
        CreateMap<CreateRestaurantRequest, RegisterRestaurantCommand>()
            .ConstructUsing(src => new RegisterRestaurantCommand(
                src.Name, src.Email, src.Password, src.PhoneNumber,
                src.Street, src.Number, src.Neighborhood, src.City, src.ZipCode,
                src.BusinessName, src.CNPJ, src.CuisineType));

        // Registration - Deliverer
        CreateMap<CreateDelivererRequest, RegisterDelivererCommand>()
            .ConstructUsing(src => new RegisterDelivererCommand(
                src.Name, src.Email, src.Password, src.PhoneNumber,
                src.Street, src.Number, src.Neighborhood, src.City, src.ZipCode,
                src.Vehicle,    // Mapeando do DTO (nome Vehicle) para o parâmetro Vehicle do Record
                src.VehiclePlate // Mapeando do DTO (nome VehiclePlate) para o parâmetro VehiclePlate do Record
            ));

        // Orders
        CreateMap<CreateOrderRequest, CreateOrderCommand>();
        CreateMap<Order, OrderResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
            .ForMember(dest => dest.TotalItems, opt => opt.MapFrom(src => src.Items.Sum(i => i.Quantity)))
            .ForMember(dest => dest.TotalValue, opt => opt.MapFrom(src => src.TotalValue))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        CreateMap<OrderItem, OrderItem>();

        // Products
        CreateMap<CreateProductRequest,CreateProductCommand>();
        CreateMap<Product, CreateProductRequest>();
        CreateMap<Product, ProductResponse>();
        CreateMap<ProductResponse, UpdateProductCommand>();
    }
}