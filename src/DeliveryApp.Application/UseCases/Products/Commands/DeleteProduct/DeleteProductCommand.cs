using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : IRequest<Unit>;
