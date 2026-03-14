using FluentValidation;

namespace DeliveryApp.Application.UseCases.Products.Commands.CreateProduct;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than zero.");
        RuleFor(x => x.RestaurantId).GreaterThan(0).WithMessage("RestaurantId is required.");
    }
}
