using Dapper;
using DeliveryApp.Application.Dtos.Users;
using DeliveryApp.Application.Interfaces;
using DeliveryApp.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DeliveryApp.Infrastructure.Queries;

public class UserQueries : IUserQueries
{
    private readonly AppDbContext _context;

    public UserQueries(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        // 1. Pegamos a conexão que o EF já configurou
        using var connection = _context.Database.GetDbConnection();

        // 2. SQL Puro para máxima performance. 
        // Importante: Use os ALIAS (AS) para bater com as propriedades do UserResponse
        const string sql = @"
            SELECT 
                Id, 
                Name, 
                Email, 
                PhoneNumber, 
                Street, 
                Number, 
                Neighborhood, 
                City, 
                ZipCode
            FROM Users";

        // 3. O Dapper faz o De-serialization direto para o Record
        return await connection.QueryAsync<UserResponse>(sql);
    }

    public async Task<UserResponse?> GetByIdAsync(int id)
    {
        using var connection = _context.Database.GetDbConnection();

        const string sql = @"
            SELECT 
                Id, Name, Email, PhoneNumber, 
                Street, Number, 
                Neighborhood, City, 
                ZipCode
            FROM Users 
            WHERE Id = @Id";

        // QueryFirstOrDefaultAsync evita erros se o ID não existir
        return await connection.QueryFirstOrDefaultAsync<UserResponse>(sql, new { Id = id });
    }
}