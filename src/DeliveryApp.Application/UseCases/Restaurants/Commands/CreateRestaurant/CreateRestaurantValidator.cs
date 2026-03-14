using FluentValidation;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantValidator : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantValidator()
    {
        RuleFor(x => x.BusinessName).NotEmpty();
        RuleFor(x => x.CNPJ).NotEmpty().Length(14);
        RuleFor(x => x.CuisineType).NotEmpty();
        RuleFor(x => x.Street).NotEmpty();
        RuleFor(x => x.Number).NotEmpty();
        RuleFor(x => x.Neighborhood).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.ZipCode).NotEmpty();
        RuleFor(x => x.UserId).GreaterThan(0);
    }
}
