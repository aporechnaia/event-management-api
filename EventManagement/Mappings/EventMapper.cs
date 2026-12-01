using EventManagement.DTOs;
using EventManagement.Models;

namespace EventManagement.Mappings;

/// <summary>
/// Mapping methods between <see cref="Event"/> and its DTOs.
/// </summary>
public static class EventMapper
{
	/// <summary>
	/// Converts an <see cref="Event"/> to an <see cref="EventResponse"/>.
	/// </summary>
	public static EventResponse ToResponse(this Event @event)
	{
		return new EventResponse
		{
			Id = @event.Id,
			Title = @event.Title,
			Description = @event.Description,
			StartAt = @event.StartAt,
			EndAt = @event.EndAt
		};
	}

	/// <summary>
	/// Converts an <see cref="EventRequest"/> to an <see cref="Event"/>.
	/// </summary>
	/// <param name="id">Id to assign to the event.</param>
	public static Event ToEvent(this EventRequest request, Guid id)
	{
		return new Event
		{
			Id = id,
			Title = request.Title!,
			Description = request.Description,
			StartAt = request.StartAt!.Value,
			EndAt = request.EndAt!.Value
		};
	}
}
