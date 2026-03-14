using AutoMapper;
using DeliveryApp.Application.Dtos.Orders;
using DeliveryApp.Domain.Exceptions;
using DeliveryApp.Domain.Interfaces;
using MediatR;

namespace DeliveryApp.Application.UseCases.Orders.Queries.GetOrderById;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetOrderByIdHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(request.Id, out var guid)) throw new DomainException("Invalid id");

        var order = await _orderRepository.GetByIdAsync(guid);
        if (order == null) return null!;

        return _mapper.Map<OrderResponse>(order);
    }
}
