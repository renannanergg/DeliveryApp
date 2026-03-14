using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Commands.UpdateUser;

public record UpdateUserCommand(
    int Id,
    string? Name,
    string? PhoneNumber,
    string? Street,
    string? Number,
    string? Neighborhood,
    string? City,
    string? ZipCode) : IRequest<Unit>;
