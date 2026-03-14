using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DeliveryApp.Application.UseCases.Orders.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public CreateOrderHandler(IUserRepository userRepository, 
        IRestaurantRepository restaurantRepository, 
        IOrderRepository orderRepository, 
        IProductRepository productRepository,
        IMessageProducer messageProducer,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _restaurantRepository = restaurantRepository;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _configuration = configuration;
        _messageProducer = messageProducer;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        // Buscar cliente e restaurante via repositórios SQL
        var user = await _userRepository.GetByIdAsync(request.CustomerId);
        if (user == null) throw new DomainException("Customer not found.");

        var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId);
        if (restaurant == null) throw new DomainException("Restaurant not found.");

        // Montar pedido usando endereço do usuário
        var items = new List<OrderItem>();
        decimal totalAmount = 0;
        foreach (var input in request.Items)
        {
            var product = await _productRepository.GetByIdAsync(input.ProductId);
            if (product == null) throw new DomainException($"Product {input.ProductId} not found.");

            items.Add(new OrderItem(product.Id, product.Name, input.Quantity, product.Price));
            totalAmount += (product.Price * input.Quantity);
        }

        var order = new Order(request.CustomerId, user.Name, restaurant, items, user.Address);

        await _orderRepository.AddAsync(order);

        var topic = _configuration["KafkaConfig:Topics:OrderCreated"];
        var createdEvent = new OrderCreatedEvent(order.Id, user.Id, totalAmount, DateTime.UtcNow);

        await _messageProducer.PublishEventAsync(topic, createdEvent);

        return order.Id;
    }
}
