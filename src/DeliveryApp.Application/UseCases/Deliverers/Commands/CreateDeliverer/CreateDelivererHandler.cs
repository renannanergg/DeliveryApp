using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Commands.CreateDeliverer;

public class CreateDelivererHandler : IRequestHandler<CreateDelivererCommand, int>
{
    private readonly IDelivererRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateDelivererHandler(IDelivererRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Handle(CreateDelivererCommand request, CancellationToken cancellationToken)
    {
        var deliverer = new Deliverer(request.Vehicle, request.VehiclePlate, request.UserId);

        await _repository.AddAsync(deliverer);
        await _unitOfWork.CommitAsync(cancellationToken);

        return deliverer.Id;
    }
}
