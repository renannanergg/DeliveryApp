using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CollectOrder;

public class CollectOrderHandler : IRequestHandler<CollectOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public CollectOrderHandler(IOrderRepository orderRepository, IMessageProducer messageProducer, IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _messageProducer = messageProducer;
        _configuration = configuration;
    }

    public async Task<Unit> Handle(CollectOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca a ordem no MongoDB
        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new DomainException("Pedido não encontrado.");

        // 2. Validação: O pedido deve estar "ReadyForPickup" para ser coletado
        if (order.Status != OrderStatus.ReadyForPickup)
            throw new DomainException("Este pedido não está pronto para coleta ou já foi coletado.");

        // 3. Validação: Garante que um entregador já aceitou o pedido anteriormente
        if (!order.DelivererId.HasValue)
            throw new DomainException("Nenhum entregador foi designado para este pedido.");

        // 4. Atualiza o status para InTransit (Em Trânsito)
        order.StartDelivery();

        // 5. Persiste no MongoDB
        await _orderRepository.UpdateAsync(order);

        var topic = _configuration["KafkaConfig:Topics:OrderPickedUp"];

        // O Kafka notificará o sistema de rastreamento do cliente
        var pickedupEvent = new OrderPickedUpEvent(
            order.Id,
            order.DelivererId.Value,
            order.DelivererName,
            DateTime.UtcNow
        );

        await _messageProducer.PublishEventAsync(topic,pickedupEvent);

        return Unit.Value;
    }
}