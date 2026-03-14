using AutoMapper;
using DeliveryApp.Application.Dtos.Restaurants;
using DeliveryApp.Application.Dtos.Deliverers;
using DeliveryApp.Application.UseCases.Registration.RegisterRestaurant;
using DeliveryApp.Application.UseCases.Registration.RegisterDeliverer;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public RegistrationController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost("restaurant")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RegisterRestaurant([FromBody] CreateRestaurantRequest request)
    {
        var command = _mapper.Map<RegisterRestaurantCommand>(request);
        var id = await _mediator.Send(command);
        return CreatedAtAction(null, new { id = id }, new { Id = id });
    }

    [HttpPost("deliverer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RegisterDeliverer([FromBody] CreateDelivererRequest request)
    {
        var command = _mapper.Map<RegisterDelivererCommand>(request);
        var id = await _mediator.Send(command);
        return CreatedAtAction(null, new { id = id }, new { Id = id });
    }
}
