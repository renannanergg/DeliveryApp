using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Name,
    string Email,
    string PhoneNumber,
    string Street,
    string Number,
    string Neighborhood,
    string City,
    string ZipCode,
    string Password) : IRequest<Unit>;
