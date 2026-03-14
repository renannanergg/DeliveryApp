using DeliveryApp.Application.Dtos.Products;
using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Queries.GetAllProducts;

public record GetAllProductsQuery() : IRequest<IEnumerable<ProductResponse>>;
