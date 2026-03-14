using FluentValidation;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CancelOrder;

public class CancelOrderValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required");
    }
}
