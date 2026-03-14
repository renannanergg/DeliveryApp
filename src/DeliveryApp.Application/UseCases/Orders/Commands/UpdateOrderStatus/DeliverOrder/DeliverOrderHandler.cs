using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.DeliverOrder;

public class DeliverOrderHandler : IRequestHandler<DeliverOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public DeliverOrderHandler(IOrderRepository orderRepository, IMessageProducer messageProducer, IConfiguration configuration )
    {
        _orderRepository = orderRepository;
        _messageProducer = messageProducer;
        _configuration = configuration;
    }

    public async Task<Unit> Handle(DeliverOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca o pedido
        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new DomainException("Pedido não encontrado.");

        // 2. Executa a transição de estado na Entidade
        order.CompleteDelivery();

        // 3. Persiste no MongoDB
        await _orderRepository.UpdateAsync(order);

        // Dispara evento para o Kafka (OrderDeliveredEvent)
        var topic = _configuration["KafkaConfig:Topics:OrderDelivered"];
        var deliveredEvent = new OrderDeliveredEvent(
            order.Id,
            DateTime.UtcNow
        );

        await _messageProducer.PublishEventAsync(topic, deliveredEvent);

        return Unit.Value;
    }
}