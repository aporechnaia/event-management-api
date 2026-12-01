using EventManagement.DTOs;
using EventManagement.Interfaces;
using EventManagement.Mappings;
using EventManagement.Models;

namespace EventManagement.Services;

/// <summary>
/// In-memory implementation of <see cref="IEventService"/>.
/// Data is lost when the application stops.
/// Must be registered as a singleton to keep data between requests.
/// </summary>
public class EventService : IEventService
{
	/// <summary>
	/// Event storage. Lives as long as the service instance.
	/// </summary>
	private readonly List<Event> _events = [];

	/// <inheritdoc/>
	public IReadOnlyList<EventResponse> GetAll()
	{
		return _events.ConvertAll(x => x.ToResponse());
	}

	/// <inheritdoc/>
	public EventResponse? GetById(Guid id)
	{
		return _events.FirstOrDefault(e => e.Id == id)?.ToResponse();
	}

	/// <inheritdoc/>
	public EventResponse Create(EventRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);

		var newEvent = request.ToEvent(Guid.NewGuid());
		_events.Add(newEvent);

		return newEvent.ToResponse();
	}

	/// <inheritdoc/>
	public EventResponse? Update(Guid id, EventRequest request)
	{
		ArgumentNullException.ThrowIfNull(request);

		var index = _events.FindIndex(e => e.Id == id);

		if (index == -1)
		{
			return null;
		}

		_events[index] = request.ToEvent(id);

		return _events[index].ToResponse();
	}

	/// <inheritdoc/>
	public bool Delete(Guid id)
	{
		return _events.RemoveAll(e => e.Id == id) > 0;
	}
}
