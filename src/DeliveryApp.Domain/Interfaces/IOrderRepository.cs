using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Enums;

namespace DeliveryApp.Domain.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetOrdersByRestaurantIdAsync(int restaurantId);
    Task<IEnumerable<Order>> GetOrdersByFilterAsync(Guid? restaurantId, int? delivererId, OrderStatus? status, int page = 1, int pageSize = 10);
    Task UpdateAsync(Order order);
}
