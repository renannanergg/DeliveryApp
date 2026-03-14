using FluentValidation;

namespace DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ReadyOrder;

public class ShipOrderValidator : AbstractValidator<ReadyOrderCommand>
{
    public ShipOrderValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required");
    }
}
