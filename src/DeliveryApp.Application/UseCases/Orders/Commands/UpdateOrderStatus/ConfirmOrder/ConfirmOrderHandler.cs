using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ConfirmOrder;

public class ConfirmOrderHandler : IRequestHandler<ConfirmOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public ConfirmOrderHandler(IOrderRepository orderRepository, IMessageProducer messageProducer, IConfiguration configuration )
    {
        _orderRepository = orderRepository;
        _messageProducer = messageProducer;
        _configuration = configuration;
    }

    public async Task<Unit> Handle(ConfirmOrderCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.Id, out var guid)) 
            throw new ArgumentException("Invalid id");

        var order = await _orderRepository.GetByIdAsync(guid);

        if (order == null) 
            throw new DomainException("Order not found");

        order.Confirm();

        await _orderRepository.UpdateAsync(order);

        var topic = _configuration["KafkaConfig:Topics:OrderConfirmed"];
        var confirmedEvent = new OrderConfirmedEvent(order.Id, DateTime.UtcNow);

        await _messageProducer.PublishEventAsync(topic, confirmedEvent);
        return Unit.Value;
    }
}
