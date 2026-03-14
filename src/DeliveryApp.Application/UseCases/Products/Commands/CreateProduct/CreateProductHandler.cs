using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRestaurantRepository _restaurantRepository;

    public CreateProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork, IRestaurantRepository restaurantRepository)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _restaurantRepository = restaurantRepository;
    }

    public async Task<Unit> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(request.RestaurantId);
        if (restaurant == null) throw new DomainException("Restaurant not found");

        var product = new Product(request.Name, request.Description, request.Price, request.RestaurantId);
        await _productRepository.AddAsync(product);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Unit.Value;
    }
}
