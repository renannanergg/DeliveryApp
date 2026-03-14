using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, string Description, decimal Price, int RestaurantId) : IRequest<Unit>;
