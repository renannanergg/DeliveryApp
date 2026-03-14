using DeliveryApp.Application.Dtos.Users;
using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Queries.GetAllUsers;

public record GetAllUsersQuery() : IRequest<IEnumerable<UserResponse>>;