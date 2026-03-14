using Dapper;
using DeliveryApp.Application.Dtos.Products;
using DeliveryApp.Application.Interfaces;
using DeliveryApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Infrastructure.Queries;

public class ProductQueries : IProductQueries
{
    private readonly AppDbContext _context;

    public ProductQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    {
        using var connection = _context.Database.GetDbConnection();
        const string sql = @"
            SELECT Id, Name, Description, Price, RestaurantId, IsActive
            FROM Products
        ";
        return await connection.QueryAsync<ProductResponse>(sql);
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        using var connection = _context.Database.GetDbConnection();
        const string sql = @"
            SELECT Id, Name, Description, Price, RestaurantId, IsActive
            FROM Products
            WHERE Id = @Id
        ";
        return await connection.QueryFirstOrDefaultAsync<ProductResponse>(sql, new { Id = id });
    }
}
