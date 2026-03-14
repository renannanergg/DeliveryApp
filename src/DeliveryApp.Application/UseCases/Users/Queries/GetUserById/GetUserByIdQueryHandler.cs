using DeliveryApp.Application.Dtos.Users;
using DeliveryApp.Application.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Queries.GetUserById;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserResponse?>
{
    private readonly IUserQueries _queries;

    public GetUserByIdHandler(IUserQueries queries)
    {
        _queries = queries;
    }

    public async Task<UserResponse?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await _queries.GetByIdAsync(request.Id);
    }
}