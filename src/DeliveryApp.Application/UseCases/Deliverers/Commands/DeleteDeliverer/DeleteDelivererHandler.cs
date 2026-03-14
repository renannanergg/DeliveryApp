using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Deliverers.Commands.DeleteDeliverer;

public class DeleteDelivererHandler : IRequestHandler<DeleteDelivererCommand, Unit>
{
    private readonly IDelivererRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDelivererHandler(IDelivererRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteDelivererCommand request, CancellationToken cancellationToken)
    {
        var deliverer = await _repository.GetByIdAsync(request.Id);

        if (deliverer == null)
            throw new DomainException("Deliverer not found");

        await _repository.DeleteAsync(deliverer);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }
}