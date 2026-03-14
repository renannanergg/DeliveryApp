using FluentValidation;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ConfirmOrder;

public class ConfirmOrderValidator : AbstractValidator<ConfirmOrderCommand>
{
    public ConfirmOrderValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required");
    }
}
