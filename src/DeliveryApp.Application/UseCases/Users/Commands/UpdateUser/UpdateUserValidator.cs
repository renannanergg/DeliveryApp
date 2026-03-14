using FluentValidation;

namespace DeliveryApp.Application.UseCases.Users.Commands.UpdateUser;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(v => v.Id).GreaterThan(0).WithMessage("O ID do usuário é obrigatório.");
        RuleFor(v => v.Name).NotEmpty().MaximumLength(150).WithMessage("O nome é obrigatório.");
        RuleFor(v => v.PhoneNumber).NotEmpty().WithMessage("O telefone é obrigatório.");

        RuleFor(v => v.Street).NotEmpty().WithMessage("A rua é obrigatória.");
        RuleFor(v => v.City).NotEmpty().WithMessage("A cidade é obrigatória.");
    }
}