using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Domain.ValueObjects;
using MediatR;

namespace DeliveryApp.Application.UseCases.Registration.RegisterDeliverer;

public class RegisterDelivererHandler : IRequestHandler<RegisterDelivererCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IDelivererRepository _delivererRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterDelivererHandler(
        IUserRepository userRepository,
        IDelivererRepository delivererRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _delivererRepository = delivererRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Unit> Handle(RegisterDelivererCommand request, CancellationToken cancellationToken)
    {
        // VOs
        var email = new Email(request.Email);
        var address = new Address(request.Street, request.Number, request.Neighborhood, request.City, request.ZipCode);

        // User
        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = new User(request.Name, email, request.PhoneNumber, address, passwordHash);
        await _userRepository.AddAsync(user);

        // Deliverer
        var deliverer = new Deliverer(request.Vehicle, request.VehiclePlate, user.Id);
        deliverer.AttachUser(user);
        await _delivererRepository.AddAsync(deliverer);

        // Commit
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }
}
