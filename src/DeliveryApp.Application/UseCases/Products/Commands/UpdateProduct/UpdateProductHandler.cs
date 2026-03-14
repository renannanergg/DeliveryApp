using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Products.Commands.UpdateProduct;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id);

        if (product == null)
            throw new DomainException("Product not found");

        // Valida e aplica cada atualização individualmente
        if (IsValidString(request.Name))
            product.UpdateName(request.Name!);

        if (IsValidString(request.Description))
            product.UpdateDescription(request.Description!);

        if (request.Price.HasValue && request.Price > 0)
            product.UpdatePrice(request.Price.Value);

        if (request.IsActive.HasValue)
            product.SetActive(request.IsActive.Value);

        await _productRepository.UpdateAsync(product);
        await _unitOfWork.CommitAsync(cancellationToken);

        return Unit.Value;
    }

    private bool IsValidString(string? value)
    => !string.IsNullOrWhiteSpace(value) && value != "string";
}
