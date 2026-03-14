using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Users.Commands.DeleteUser;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, Unit>
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteUserHandler(IUserRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(request.Id);
        if (user == null)
            throw new DomainException("User not found");

        await _repository.DeleteAsync(user);

        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value; 
    }
}