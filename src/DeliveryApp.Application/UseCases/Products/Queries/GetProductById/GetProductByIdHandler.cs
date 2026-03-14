using AutoMapper;
using DeliveryApp.Application.Dtos.Products;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Queries.GetProductById;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductByIdHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);
        if (product == null) return null!;
        return _mapper.Map<ProductResponse>(product);
    }
}
