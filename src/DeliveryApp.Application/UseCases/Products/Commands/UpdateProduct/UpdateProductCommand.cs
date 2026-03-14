using MediatR;
namespace DeliveryApp.Application.UseCases.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    int Id,
    string? Name,
    string? Description,
    decimal? Price,
    bool? IsActive
) : IRequest<Unit>;
