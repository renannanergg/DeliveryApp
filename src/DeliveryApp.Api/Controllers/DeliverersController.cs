using AutoMapper;
using DeliveryApp.Application.Dtos.Deliverers;
using DeliveryApp.Application.UseCases.Deliverers.Queries.GetAllDeliverers;
using DeliveryApp.Application.UseCases.Deliverers.Queries.GetDelivererById;
using DeliveryApp.Application.UseCases.Deliverers.Commands.CreateDeliverer;
using DeliveryApp.Application.UseCases.Deliverers.Commands.UpdateDeliverer;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using DeliveryApp.Application.UseCases.Deliverers.Commands.DeleteDeliverer;

namespace DeliveryApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeliverersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public DeliverersController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [ProducesResponseType(typeof(IEnumerable<DelivererResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllDeliverersQuery());
        return Ok(result);
    }

    [ProducesResponseType(typeof(DelivererResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetDelivererByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDelivererRequest request)
    {
        var command = new UpdateDelivererCommand(
            id,
            request.Vehicle,
            request.VehiclePlate
        );
        
        await _mediator.Send(command);
        return NoContent();
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteDelivererCommand(id));
        return NoContent(); 
    }
}
