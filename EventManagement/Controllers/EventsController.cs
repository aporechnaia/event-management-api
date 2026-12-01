using EventManagement.DTOs;
using EventManagement.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Controllers;

/// <summary>
/// REST API endpoints for managing events.
/// </summary>
[Route("events")]
[ApiController]
public class EventsController(IEventService eventService) : ControllerBase
{
	private readonly IEventService _eventService = eventService;

	/// <summary>
	/// Returns all events.
	/// </summary>
	[HttpGet]
	[ProducesResponseType(StatusCodes.Status200OK)]
	public ActionResult<IReadOnlyList<EventResponse>> GetAll()
	{
		return Ok(_eventService.GetAll());
	}

	/// <summary>
	/// Returns the event with the specified id.
	/// </summary>
	/// <response code="200">The event was found.</response>
	/// <response code="404">No event with the specified id exists.</response>
	[HttpGet("{id}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
	public ActionResult<EventResponse> GetById(Guid id)
	{
		var item = _eventService.GetById(id);
		return item is null ? NotFound() : Ok(item);
	}

	/// <summary>
	/// Creates a new event.
	/// </summary>
	/// <response code="201">The event was created.</response>
	/// <response code="400">The request data is invalid.</response>
	[HttpPost]
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
	public ActionResult<EventResponse> Create(EventRequest request)
	{
		var item = _eventService.Create(request);
		return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
	}

	/// <summary>
	/// Replaces all fields of the event with the specified id.
	/// </summary>
	/// <response code="200">The event was updated.</response>
	/// <response code="400">The request data is invalid.</response>
	/// <response code="404">No event with the specified id exists.</response>
	[HttpPut("{id}")]
	[ProducesResponseType(StatusCodes.Status200OK)]
	[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
	[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
	public ActionResult<EventResponse> Update(Guid id, EventRequest request)
	{
		var itemUpdated = _eventService.Update(id, request);
		return itemUpdated is null ? NotFound() : Ok(itemUpdated);
	}

	/// <summary>
	/// Deletes the event with the specified id.
	/// </summary>
	/// <response code="204">The event was deleted.</response>
	/// <response code="404">No event with the specified id exists.</response>
	[HttpDelete("{id}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
	public IActionResult Delete(Guid id)
	{
		var isDeleted = _eventService.Delete(id);
		return isDeleted ? NoContent() : NotFound();
	}
}