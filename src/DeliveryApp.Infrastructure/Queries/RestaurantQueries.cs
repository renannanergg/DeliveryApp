using Dapper;
using DeliveryApp.Application.Dtos.Restaurants;
using DeliveryApp.Application.Interfaces;
using DeliveryApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Infrastructure.Queries;

public class RestaurantQueries : DeliveryApp.Application.Interfaces.IRestaurantQueries
{
    private readonly AppDbContext _context;

    public RestaurantQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RestaurantResponse>> GetAllAsync()
    {
        var sql = @"SELECT Id, BusinessName, CNPJ, CuisineType, Street, Number, Neighborhood, City, ZipCode, UserId FROM Restaurants";
        using var conn = _context.Database.GetDbConnection();
        var result = await conn.QueryAsync<RestaurantResponse>(sql);
        return result;
    }

    public async Task<RestaurantResponse?> GetByIdAsync(int id)
    {
        var sql = @"SELECT Id, BusinessName, CNPJ, CuisineType, Street, Number, Neighborhood, City, ZipCode, UserId FROM Restaurants WHERE Id = @Id";
        using var conn = _context.Database.GetDbConnection();
        var result = await conn.QuerySingleOrDefaultAsync<RestaurantResponse>(sql, new { Id = id });
        return result;
    }
}
