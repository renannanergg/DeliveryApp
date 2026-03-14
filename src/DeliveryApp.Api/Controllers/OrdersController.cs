using AutoMapper;
using DeliveryApp.Application.Dtos.Orders;
using DeliveryApp.Application.UseCases.Orders.Commands.AcceptOrder;
using DeliveryApp.Application.UseCases.Orders.Commands.CreateOrder;
using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus;
using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CancelOrder;
using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.CollectOrder;
using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ConfirmOrder;
using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.DeliverOrder;
using DeliveryApp.Application.UseCases.Orders.Commands.UpdateOrderStatus.ReadyOrder;
using DeliveryApp.Application.UseCases.Orders.Queries.GetAllOrders;
using DeliveryApp.Application.UseCases.Orders.Queries.GetOrderById;
using DeliveryApp.Domain.Entities;
using DeliveryApp.Domain.Enums;
using DeliveryApp.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public OrdersController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        var command = _mapper.Map<CreateOrderCommand>(request);
        var id = await _mediator.Send(command);
        var response = await _mediator.Send(new GetOrderByIdQuery(id.ToString()));
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id)
    {
        var response = await _mediator.Send(new GetOrderByIdQuery(id));
        if (response == null) return NotFound();
        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? restaurantId, [FromQuery] int? delivererId, [FromQuery] OrderStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        Guid? restGuid = null;
        if (!string.IsNullOrWhiteSpace(restaurantId) && Guid.TryParse(restaurantId, out var parsed)) restGuid = parsed;

        var result = await _mediator.Send(new GetAllOrdersQuery(restGuid, delivererId, status, page, pageSize));
        return Ok(result);
    }

    [HttpPatch("{id}/confirm")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(string id)
    {
        var result = await _mediator.Send(new ConfirmOrderCommand(id));
        return NoContent();
    }

    [HttpPatch("{id}/ready")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ready(string id)
    {
        var result = await _mediator.Send(new ReadyOrderCommand(id));
        return NoContent();
    }

    [HttpPatch("{id}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(string id)
    {
        await _mediator.Send(new CancelOrderCommand(id));
        return NoContent();
    }

    [HttpPatch("{id}/accept")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AcceptOrder(Guid id, [FromBody] AcceptOrderRequest request)
    {
        await _mediator.Send(new AcceptOrderCommand(id, request.DelivererId));
        return NoContent();
    }

    [HttpPatch("{id}/collect")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CollectOrder(Guid id)
    {
        await _mediator.Send(new CollectOrderCommand(id));
        return NoContent();
    }

    [HttpPatch("{id}/deliver")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DeliverOrder(Guid id)
    {
        await _mediator.Send(new DeliverOrderCommand(id));
        return NoContent();
    }
}
