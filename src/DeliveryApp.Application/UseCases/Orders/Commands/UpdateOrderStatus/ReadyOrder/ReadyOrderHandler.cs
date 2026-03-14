using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ReadyOrder;
using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ReadyOrder;

public class ReadyOrderHandler : IRequestHandler<ReadyOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public ReadyOrderHandler(IOrderRepository orderRepository, IMessageProducer messageProducer, IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _configuration = configuration;
        _messageProducer = messageProducer;
    }

    public async Task<Unit> Handle(ReadyOrderCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.Id, out var guid)) throw new ArgumentException("Invalid id");

        var order = await _orderRepository.GetByIdAsync(guid);

        if (order == null) 
            throw new DomainException("Order not found");

        if (order.Status != OrderStatus.Confirmed)
            throw new DomainException("Only confirmed orders can be set as ready for pickup");

        // Restaurante preparou, aguardando entregador
        order.MarkAsReadyForPickup();

        await _orderRepository.UpdateAsync(order);

        var topic = _configuration["KafkaConfig:Topics:OrderReady"];
        var readyEvent = new OrderReadyEvent(order.Id, DateTime.UtcNow);

        await _messageProducer.PublishEventAsync(topic, readyEvent);

        return Unit.Value;
    }
}
