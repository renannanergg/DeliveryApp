using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CancelOrder;

public class CancelOrderHandler : IRequestHandler<CancelOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public CancelOrderHandler(IOrderRepository orderRepository, IMessageProducer messageProducer, IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _messageProducer = messageProducer;
        _configuration = configuration;
    }

    public async Task<Unit> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.Id, out var guid)) throw new DomainException("ID inválido.");

        var order = await _orderRepository.GetByIdAsync(guid);

        if (order == null) 
            throw new DomainException("Pedido não encontrado.");

        if (order.Status == OrderStatus.Delivered) 
            throw new DomainException("Delivered orders cannot be cancelled");

        order.Cancel();

        await _orderRepository.UpdateAsync(order);

        // Notificação via Kafka
        var topic = _configuration["KafkaConfig:Topics:OrderCancelled"];
        var cancelledEvent = new OrderCancelledEvent(
            order.Id,
            "Cancelado pelo usuário/restaurante",
            DateTime.UtcNow
        );

        await _messageProducer.PublishEventAsync(topic, cancelledEvent);
        return Unit.Value;
    }
}
