namespace DeliveryApp.Domain.Events;
public record OrderAcceptedEvent(
    Guid OrderId,
    int DelivererId,
    string DelivererName,
    DateTime AcceptedAt
);