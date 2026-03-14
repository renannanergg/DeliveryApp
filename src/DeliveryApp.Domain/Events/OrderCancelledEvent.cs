namespace DeliveryApp.Domain.Events;

public record OrderCancelledEvent(
    Guid OrderId,
    string Reason,
    DateTime CancelledAt
);