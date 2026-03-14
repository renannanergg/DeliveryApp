using DeliveryApp.Domain.Events;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DeliveryApp.Application.UseCases.Orders.Commands.AcceptOrder;

public class AcceptOrderHandler : IRequestHandler<AcceptOrderCommand, Unit>
{
    private readonly IOrderRepository _orderRepository; // Repositório MongoDB
    private readonly IDelivererRepository _delivererRepository; // Repositório SQL Server
    private readonly IMessageProducer _messageProducer;
    private readonly IConfiguration _configuration;

    public AcceptOrderHandler(
        IOrderRepository orderRepository,
        IDelivererRepository delivererRepository,
        IMessageProducer messageProducer,
        IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _delivererRepository = delivererRepository;
        _configuration = configuration;
        _messageProducer = messageProducer;
    }

    public async Task<Unit> Handle(AcceptOrderCommand request, CancellationToken cancellationToken)
    {
        // 1. Validar se o entregador existe no SQL Server
        var deliverer = await _delivererRepository.GetByIdAsync(request.DelivererId);
        if (deliverer == null)
            throw new DomainException("Entregador não encontrado no sistema.");

        // 2. Buscar a ordem no MongoDB
        var order = await _orderRepository.GetByIdAsync(request.OrderId);
        if (order == null)
            throw new DomainException("Pedido não encontrado.");

        order.AssignDeliverer(deliverer.Id, deliverer.User.Name);

        // 4. Persistir a alteração no MongoDB
        await _orderRepository.UpdateAsync(order);

        var topic = _configuration["KafkaConfig:Topics:OrderAccepted"];
        var acceptedEvent = new OrderAcceptedEvent(order.Id, deliverer.Id, deliverer.User.Name, DateTime.UtcNow);

        await _messageProducer.PublishEventAsync(topic, acceptedEvent);


        return Unit.Value;
    }
}