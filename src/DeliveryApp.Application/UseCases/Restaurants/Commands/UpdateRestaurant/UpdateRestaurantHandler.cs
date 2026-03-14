using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Domain.ValueObjects;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantHandler : IRequestHandler<UpdateRestaurantCommand, Unit>
{
    private readonly IRestaurantRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateRestaurantHandler(IRestaurantRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _repository.GetByIdAsync(request.Id);
        if (restaurant == null) throw new DomainException("Restaurant not found");

        // 1. Atualiza dados básicos apenas se forem válidos
        var businessName = IsValid(request.BusinessName) ? request.BusinessName! : restaurant.BusinessName;
        var cuisineType = IsValid(request.CuisineType) ? request.CuisineType! : restaurant.CuisineType;

        // 2. Mescla o endereço mantendo os valores originais se os campos forem inválidos
        var street = IsValid(request.Street) ? request.Street! : restaurant.Address.Street;
        var number = IsValid(request.Number) ? request.Number! : restaurant.Address.Number;
        var neighborhood = IsValid(request.Neighborhood) ? request.Neighborhood! : restaurant.Address.Neighborhood;
        var city = IsValid(request.City) ? request.City! : restaurant.Address.City;
        var zipCode = IsValid(request.ZipCode) ? request.ZipCode! : restaurant.Address.ZipCode;

        // Criamos o novo Value Object com os dados mesclados ou mantidos
        var address = new Address(street, number, neighborhood, city, zipCode);

        // 3. Aplica a atualização na entidade
        restaurant.UpdateInfo(businessName, cuisineType, address);

        // 4. Persiste
        await _repository.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }

    /// <summary>
    /// Valida se o campo contém dados reais, ignorando espaços, nulos e o padrão "string" do Swagger.
    /// </summary>
    private bool IsValid(string? value)
        => !string.IsNullOrWhiteSpace(value) && value != "string";
}
