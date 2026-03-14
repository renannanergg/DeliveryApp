namespace DeliveryApp.Domain.Enums;

public enum OrderStatus
{
    Pending = 0,         // Criado, aguardando restaurante aceitar
    Confirmed = 1,       // Restaurante aceitou
    ReadyForPickup = 2,  // Restaurante preparou, aguardando entregador
    InTransit = 3,       // Entregador coletou e está indo entregar
    Delivered = 4,       // Entregue
    Cancelled = 5        // Cancelado
}