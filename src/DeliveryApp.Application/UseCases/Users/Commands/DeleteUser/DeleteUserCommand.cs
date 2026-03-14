using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Commands.DeleteUser;
public record DeleteUserCommand(int Id) : IRequest<Unit>;
