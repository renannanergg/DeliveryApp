using DeliveryApp.Application.Common.Behaviors;
using DeliveryApp.Application.Interfaces;
using DeliveryApp.Application.Mappings;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Infrastructure.Context;
using DeliveryApp.Infrastructure.Messaging;
using DeliveryApp.Infrastructure.Queries;
using DeliveryApp.Infrastructure.Repositories;
using DeliveryApp.Infrastructure.Security;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace DeliveryApp.IoC;

public static class DependencyInjectionConfig
{
        // Ensure MongoDB Bson serializers are configured only once
        private static readonly object _mongoInitLock = new();
        private static bool _mongoSerializersConfigured = false;

        private static void EnsureMongoSerializersConfigured()
        {
            if (_mongoSerializersConfigured) return;

            lock (_mongoInitLock)
            {
                if (_mongoSerializersConfigured) return;

                // Register Guid serializer to use Standard representation (RFC 4122)
                BsonSerializer.RegisterSerializer(typeof(Guid), new GuidSerializer(GuidRepresentation.Standard));

                _mongoSerializersConfigured = true;
            }
        }

    public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
            // Configure MongoDB BSON serializers before creating MongoClient
            EnsureMongoSerializersConfigured();
        // ---  Infrastructure - SQL Server ---
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // ---  Infrastructure - MongoDB ---
        services.AddSingleton<IMongoClient>(sp =>
            new MongoClient(configuration["MongoSettings:ConnectionString"]));

        // Register IMongoDatabase and OrderRepository
        services.AddSingleton<IMongoDatabase>(sp =>
        {
            var client = sp.GetRequiredService<IMongoClient>();
            var dbName = configuration["MongoSettings:Database"] ?? "deliveryapp";
            return client.GetDatabase(dbName);
        });

        services.AddScoped<IPasswordHasher, PasswordHasher>();

        // ---  Repositories (SQL/NoSQL) ---
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRestaurantRepository, RestaurantRepository>();
        services.AddScoped<IDelivererRepository, DelivererRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        // Queries (Dapper) - leitura otimizada
        services.AddScoped<IRestaurantQueries, RestaurantQueries>();
        services.AddScoped<IDelivererQueries, DelivererQueries>();
        services.AddScoped<IUserQueries, UserQueries>();
        services.AddScoped<IProductQueries, ProductQueries>();

        services.AddAutoMapper(typeof(ValidationBehavior<,>).Assembly);

        // ---  Application - MediatR & Pipeline Behaviors ---
        services.AddMediatR(cfg => 
        {
            cfg.RegisterServicesFromAssembly(typeof(ValidationBehavior<,>).Assembly);
            
            // REGISTRO DO MIDDLEWARE (BEHAVIOR)
            // Isso diz ao MediatR: "Antes de rodar qualquer Handler, passe pelo ValidationBehavior"
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        
        // --- FluentValidation ---
        services.AddValidatorsFromAssembly(typeof(ValidationBehavior<,>).Assembly);

        // ---  Kafka / External Services ---
        services.AddSingleton<IMessageProducer, KafkaProducer>();

        // Unit of Work - expose DbContext save via Domain interface for Handlers
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());
    }
}