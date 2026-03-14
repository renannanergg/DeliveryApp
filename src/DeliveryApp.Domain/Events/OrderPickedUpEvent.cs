namespace DeliveryApp.Domain.Events;

public record OrderPickedUpEvent(
    Guid OrderId,
    int DelivererId,
    string DelivererName,
    DateTime EventTimestamp
);