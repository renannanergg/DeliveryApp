using DeliveryApp.Application.Dtos.Users;

namespace DeliveryApp.Application.Interfaces;

public interface IUserQueries
{
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task<UserResponse?> GetByIdAsync(int id);
}