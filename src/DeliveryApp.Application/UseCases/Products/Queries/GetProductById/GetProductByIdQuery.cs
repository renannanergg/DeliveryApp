using DeliveryApp.Application.Dtos.Products;
using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IRequest<ProductResponse>;
