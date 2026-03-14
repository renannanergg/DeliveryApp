using DeliveryApp.Application.Dtos.Users;
using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Queries.GetUserById;

public record GetUserByIdQuery(int Id) : IRequest<UserResponse?>;