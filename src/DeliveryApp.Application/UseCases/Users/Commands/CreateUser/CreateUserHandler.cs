using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Domain.ValueObjects;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using System.Net;
using System.Xml.Linq;

namespace DeliveryApp.Application.UseCases.Users.Commands.CreateUser;

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Criamos os VOs (Se algum dado for inválido, o erro estoura aqui)
        var email = new Email(request.Email);

        var address = new Address(
            request.Street,
            request.Number,
            request.Neighborhood,
            request.City,
            request.ZipCode
        );

        // 2. Simulamos o Hash da senha (que será nosso próximo passo do plano)
        var passwordHash = _passwordHasher.Hash(request.Password);

        // 3. Instanciamos o Usuário com os VOs
        var user = new User(
            request.Name,
            email,
            request.PhoneNumber,
            address,
            passwordHash
        );

        // 4. Persistência
        await _userRepository.AddAsync(user);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Unit.Value;
    }

   
}