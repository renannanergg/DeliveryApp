using FluentValidation;

namespace DeliveryApp.Application.UseCases.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(v => v.Name).NotEmpty().MaximumLength(150);
        RuleFor(v => v.Email).EmailAddress().NotEmpty();
        RuleFor(v => v.Password).MinimumLength(6);
    }
}