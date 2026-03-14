using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using DeliveryApp.Domain.ValueObjects;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace DeliveryApp.Application.UseCases.Users.Commands.UpdateUser;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Unit>
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserHandler(IUserRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Busca a entidade original no banco (com tracking do EF)
        var user = await _repository.GetByIdAsync(request.Id);
        if (user == null) throw new DomainException("User not found");

        // 2. Atualiza Nome se for válido (não nulo, não vazio e não o padrão "string" do Swagger)
        if (IsValid(request.Name))
        {
            user.UpdateName(request.Name);
        }

        // 3. Atualiza Telefone se for válido
        if (IsValid(request.PhoneNumber))
        {
            user.UpdatePhoneNumber(request.PhoneNumber);
        }

        // 4. Mágica do Endereço: Se o campo do request for inválido, mantém o que já está no banco
        var street = IsValid(request.Street) ? request.Street : user.Address.Street;
        var number = IsValid(request.Number) ? request.Number : user.Address.Number;
        var neighborhood = IsValid(request.Neighborhood) ? request.Neighborhood : user.Address.Neighborhood;
        var city = IsValid(request.City) ? request.City : user.Address.City;
        var zipCode = IsValid(request.ZipCode) ? request.ZipCode : user.Address.ZipCode;

        // Criamos o novo Value Object com os dados mesclados
        var newAddress = new Address(street, number, neighborhood, city, zipCode);
        user.UpdateAddress(newAddress);

        // 5. Persiste as mudanças
        await _repository.UpdateAsync(user);
        await _unitOfWork.CommitAsync(cancellationToken);
        return Unit.Value;
    }

    /// <summary>
    /// Verifica se o valor enviado é útil para atualização.
    /// Bloqueia nulos, espaços vazios e o valor padrão gerado pelo Swagger.
    /// </summary>
    private bool IsValid(string value)
        => !string.IsNullOrWhiteSpace(value) && value != "string";
}