using EventManagement.DTOs;

namespace EventManagement.Interfaces;

/// <summary>
/// Provides operations for managing events.
/// </summary>
public interface IEventService
{
	/// <summary>
	/// Returns all events.
	/// </summary>
	IReadOnlyList<EventResponse> GetAll();

	/// <summary>
	/// Returns the event with the specified id.
	/// </summary>
	/// <returns>The event, or <c>null</c> if not found.</returns>
	EventResponse? GetById(Guid id);

	/// <summary>
	/// Creates a new event and assigns it an id.
	/// </summary>
	/// <returns>The created event.</returns>
	EventResponse Create(EventRequest request);

	/// <summary>
	/// Replaces all fields of the event with the specified id.
	/// </summary>
	/// <returns>The updated event, or <c>null</c> if not found.</returns>
	EventResponse? Update(Guid id, EventRequest request);

	/// <summary>
	/// Deletes the event with the specified id.
	/// </summary>
	/// <returns><c>true</c> if the event was deleted; <c>false</c> if not found.</returns>
	bool Delete(Guid id);
}