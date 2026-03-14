using FluentValidation;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantValidator : AbstractValidator<UpdateRestaurantCommand>
{
    public UpdateRestaurantValidator()
    {
        // O Id é obrigatório para localizar o registro, por isso mantém-se sem o .When()
        RuleFor(x => x.Id).GreaterThan(0);

        // Cada regra abaixo só será executada se o valor for enviado (não nulo/vazio)
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("BusinessName deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.BusinessName));

        RuleFor(x => x.CuisineType)
            .NotEmpty().WithMessage("CuisineType deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.CuisineType));

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.Street));

        RuleFor(x => x.Number)
            .NotEmpty().WithMessage("Number deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.Number));

        RuleFor(x => x.Neighborhood)
            .NotEmpty().WithMessage("Neighborhood deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.Neighborhood));

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.ZipCode)
            .NotEmpty().WithMessage("ZipCode deve ser informado.")
            .When(x => !string.IsNullOrEmpty(x.ZipCode));
    }
}
