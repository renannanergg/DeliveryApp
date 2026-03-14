using Dapper;
using DeliveryApp.Application.Dtos.Deliverers;
using DeliveryApp.Application.Interfaces;
using DeliveryApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Infrastructure.Queries;

public class DelivererQueries : DeliveryApp.Application.Interfaces.IDelivererQueries
{
    private readonly AppDbContext _context;

    public DelivererQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DelivererResponse>> GetAllAsync()
    {
        var sql = @"
             SELECT 
                d.Id, 
                u.Name AS Name, 
                CASE d.Vehicle 
                    WHEN 1 THEN 'Bicycle'
                    WHEN 2 THEN 'Motorcycle'
                    WHEN 3 THEN 'Car'
                END AS Vehicle, 
                d.VehiclePlate, 
                d.IsAvailable, 
                d.UserId 
            FROM Deliverers d
            INNER JOIN Users u ON d.UserId = u.Id";

        using var conn = _context.Database.GetDbConnection();
        return await conn.QueryAsync<DelivererResponse>(sql);
    }

    public async Task<DelivererResponse?> GetByIdAsync(int id)
    {
        var sql = @"
        SELECT 
            d.Id, 
            u.Name AS Name, 
            CASE d.Vehicle 
                WHEN 1 THEN 'Bicycle'
                WHEN 2 THEN 'Motorcycle'
                WHEN 3 THEN 'Car'
            END AS Vehicle, 
            d.VehiclePlate, 
            d.IsAvailable, 
            d.UserId 
        FROM Deliverers d
        INNER JOIN Users u ON d.UserId = u.Id
        WHERE d.Id = @Id";

        using var conn = _context.Database.GetDbConnection();
        return await conn.QuerySingleOrDefaultAsync<DelivererResponse>(sql, new { Id = id });
    }
}
