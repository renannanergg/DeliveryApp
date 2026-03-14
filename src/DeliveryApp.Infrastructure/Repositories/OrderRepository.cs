using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Infrastructure.Context;
using MongoDB.Driver;

namespace DeliveryApp.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _collection;

    // Expose collection for advanced operations if necessary (internal use)
    public IMongoCollection<Order> InnerCollection => _collection;

    public OrderRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Order>("orders");
        _collection.Indexes.CreateOne(new CreateIndexModel<Order>(Builders<Order>.IndexKeys.Ascending("restaurant.Id")));
    }

    public async Task AddAsync(Order order)
    {
        await _collection.InsertOneAsync(order);
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Id, id);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Order>> GetOrdersByRestaurantIdAsync(int restaurantId)
    {
        // Filter using the embedded restaurant.Id field
        var filter = Builders<Order>.Filter.Eq("restaurant.Id", restaurantId);
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<IEnumerable<Order>> GetOrdersByFilterAsync(Guid? restaurantId, int? delivererId, OrderStatus? status, int page = 1, int pageSize = 10)
    {
        var builder = Builders<Order>.Filter;
        var filters = new List<FilterDefinition<Order>>();

        if (restaurantId.HasValue)
        {
            // If restaurantId is passed as GUID in this system, match accordingly; otherwise if stored as int use "restaurant.Id"
            filters.Add(builder.Eq("restaurant.Id", restaurantId.Value));
        }

        // Filtro por Entregador (Novo)
        if (delivererId.HasValue)
        {
            filters.Add(builder.Eq(o => o.DelivererId, delivererId.Value));
        }

        if (status.HasValue)
        {
            filters.Add(builder.Eq(o => o.Status, status.Value));
        }

        var filter = filters.Count == 0 ? builder.Empty : builder.And(filters);

        return await _collection.Find(filter)
            .SortByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        var filter = Builders<Order>.Filter.Eq(o => o.Id, order.Id);
        await _collection.ReplaceOneAsync(filter, order);
    }
}
