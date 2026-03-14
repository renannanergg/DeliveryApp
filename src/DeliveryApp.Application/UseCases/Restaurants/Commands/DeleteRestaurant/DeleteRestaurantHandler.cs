using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Restaurants.Commands.DeleteRestaurant;

public class DeleteRestaurantHandler : IRequestHandler<DeleteRestaurantCommand, Unit>
{
    private readonly IRestaurantRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteRestaurantHandler(IRestaurantRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
    {
        var restaurant = await _repository.GetByIdAsync(request.Id);
        if (restaurant == null) throw new DomainException("Restaurant not found");

        // Regra de negócio opcional: não deletar se tiver algo ativo
        // await _orderRepository.ValidateNoActiveOrders(request.Id);

        await _repository.DeleteAsync(restaurant);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }
}