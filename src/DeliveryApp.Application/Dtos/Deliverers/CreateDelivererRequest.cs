using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Application.Dtos.Deliverers;

public record CreateDelivererRequest(
    string Name,          // Adicionado
    string Email,         // Adicionado
    string Password,      // Adicionado
    string PhoneNumber,   // Adicionado
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    VehicleType Vehicle,
    string VehiclePlate);
