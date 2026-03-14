using DeliveryApp.Domain.Enums;
using MediatR;

namespace DeliveryApp.Application.UseCases.Registration.RegisterDeliverer;

public record RegisterDelivererCommand(
    string Name,
    string Email,
    string Password,
    string PhoneNumber,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    VehicleType Vehicle,
    string VehiclePlate) : IRequest<Unit>;
