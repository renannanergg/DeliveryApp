using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Domain.ValueObjects;
using MediatR;

namespace DeliveryApp.Application.UseCases.Registration.RegisterRestaurant;

public class RegisterRestaurantHandler : IRequestHandler<RegisterRestaurantCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterRestaurantHandler(
        IUserRepository userRepository,
        IRestaurantRepository restaurantRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _restaurantRepository = restaurantRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Unit> Handle(RegisterRestaurantCommand request, CancellationToken cancellationToken)
    {
        // 1. Criar VOs
        var email = new Email(request.Email);
        var address = new Address(request.Street, request.Number, request.Neighborhood, request.City, request.ZipCode);

        // 2. Criar usuário
        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = new User(request.Name, email, request.PhoneNumber, address, passwordHash);

        await _userRepository.AddAsync(user);

        // 3. Criar restaurante vinculado ao usuário
        var restaurant = new Restaurant(request.BusinessName, request.CNPJ, request.CuisineType, address, user.Id);
        restaurant.AttachUser(user);
        await _restaurantRepository.AddAsync(restaurant);

        // 4. Commit atômico
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }
}
