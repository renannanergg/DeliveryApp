using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Commands.UpdateDeliverer;

public class UpdateDelivererHandler : IRequestHandler<UpdateDelivererCommand, Unit>
{
    private readonly IDelivererRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDelivererHandler(IDelivererRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateDelivererCommand request, CancellationToken cancellationToken)
    {
        var deliverer = await _repository.GetByIdAsync(request.Id);
        if (deliverer == null) throw new DomainException("Deliverer not found");
    
        deliverer.UpdateVehicleInfo(request.Vehicle, request.VehiclePlate);

        await _repository.UpdateAsync(deliverer);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }
}
