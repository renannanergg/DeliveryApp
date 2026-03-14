namespace DeliveryApp.Domain.Events;

public record OrderReadyEvent(
    Guid OrderId,
    DateTime ReadyAt
);