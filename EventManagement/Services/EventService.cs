using EventManagement.DTOs;
using EventManagement.Interfaces;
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
	public EventResponse Create(EventRequest request)
	{
		throw new NotImplementedException();
	}

	/// <inheritdoc/>
	public bool Delete(Guid id)
	{
		throw new NotImplementedException();
	}

	/// <inheritdoc/>
	public IReadOnlyList<EventResponse> GetAll()
	{
		throw new NotImplementedException();
	}

	/// <inheritdoc/>
	public EventResponse? GetById(Guid id)
	{
		throw new NotImplementedException();
	}

	/// <inheritdoc/>
	public EventResponse? Update(Guid id, EventRequest request)
	{
		throw new NotImplementedException();
	}
}
