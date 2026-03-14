using AutoMapper;
using DeliveryApp.Application.Dtos.Products;
using DeliveryApp.Application.Interfaces;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Queries.GetAllProducts;

public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductResponse>>
{
    private readonly IProductQueries _productQueries;
    private readonly IMapper _mapper;

    public GetAllProductsHandler(IMapper mapper, IProductQueries productQueries )
    {
        _mapper = mapper;
        _productQueries = productQueries;
    }

    public async Task<IEnumerable<ProductResponse>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productQueries.GetAllAsync();
        return products.Select(p => _mapper.Map<ProductResponse>(p));
    }
}
