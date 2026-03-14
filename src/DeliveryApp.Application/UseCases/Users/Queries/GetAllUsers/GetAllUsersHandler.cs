using DeliveryApp.Application.Dtos.Users;
using DeliveryApp.Application.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Queries.GetAllUsers;

public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserResponse>>
{
    private readonly IUserQueries _queries;

    public GetAllUsersHandler(IUserQueries queries)
    {
        _queries = queries;
    }

    public async Task<IEnumerable<UserResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        
        return await _queries.GetAllAsync();
    }
}