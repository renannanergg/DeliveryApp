using AutoMapper;
using DeliveryApp.Application.Dtos.Restaurants;
using DeliveryApp.Application.UseCases.Restaurants.Commands.CreateRestaurant;
using DeliveryApp.Application.UseCases.Restaurants.Commands.DeleteRestaurant;
using DeliveryApp.Application.UseCases.Restaurants.Commands.UpdateRestaurant;
using DeliveryApp.Application.UseCases.Restaurants.Queries.GetAllRestaurants;
using DeliveryApp.Application.UseCases.Restaurants.Queries.GetRestaurantById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public RestaurantsController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RestaurantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllRestaurantsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RestaurantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetRestaurantByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRestaurantRequest request)
    {
        var command = new UpdateRestaurantCommand(
            id,
            request.BusinessName,
            request.CuisineType,
            request.Street,
            request.Number,
            request.Neighborhood,
            request.City,
            request.ZipCode
        );

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteRestaurantCommand(id));
        return NoContent(); 
    }
}
