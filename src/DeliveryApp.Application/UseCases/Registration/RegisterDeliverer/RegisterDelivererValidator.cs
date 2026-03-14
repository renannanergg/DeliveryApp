using FluentValidation;

namespace DeliveryApp.Application.UseCases.Registration.RegisterDeliverer;

public class RegisterDelivererValidator : AbstractValidator<RegisterDelivererCommand>
{
    public RegisterDelivererValidator()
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

        RuleFor(x => x.Vehicle).IsInEnum();
        RuleFor(x => x.VehiclePlate).NotEmpty();
    }
}
