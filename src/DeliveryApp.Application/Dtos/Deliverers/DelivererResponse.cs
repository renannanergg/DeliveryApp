using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Application.Dtos.Deliverers;

public record DelivererResponse(
    int Id,
    string Name, 
    string Vehicle,
    string VehiclePlate,
    bool IsAvailable,
    int UserId
);
