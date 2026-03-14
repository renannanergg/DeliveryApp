using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Domain.ValueObjects;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantHandler : IRequestHandler<CreateRestaurantCommand, Unit>
{
    private readonly IRestaurantRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRestaurantHandler(IRestaurantRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(CreateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var address = new Address(request.Street, request.Number, request.Neighborhood, request.City, request.ZipCode);
        var restaurant = new Restaurant(request.BusinessName, request.CNPJ, request.CuisineType, address, request.UserId);

        await _repository.AddAsync(restaurant);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Unit.Value;
    }
}
