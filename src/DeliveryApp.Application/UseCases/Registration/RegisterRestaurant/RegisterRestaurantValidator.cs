using FluentValidation;

namespace DeliveryApp.Application.UseCases.Registration.RegisterRestaurant;

public class RegisterRestaurantValidator : AbstractValidator<RegisterRestaurantCommand>
{
    public RegisterRestaurantValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.PhoneNumber).NotEmpty();
        RuleFor(x => x.Street).NotEmpty();
        RuleFor(x => x.Number).NotEmpty();
        RuleFor(x => x.Neighborhood).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.ZipCode).NotEmpty();

        RuleFor(x => x.BusinessName).NotEmpty();
        RuleFor(x => x.CNPJ).NotEmpty().Length(14);
        RuleFor(x => x.CuisineType).NotEmpty();
    }
}
