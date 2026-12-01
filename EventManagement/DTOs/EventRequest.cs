using System.ComponentModel.DataAnnotations;

namespace EventManagement.DTOs;

/// <summary>
/// Request body for creating or updating an event.
/// </summary>
public class EventRequest
{
	/// <summary>
	/// Event title. Required.
	/// </summary>
	[Required]
	public string? Title { get; set; }

	/// <summary>
	/// Optional event description.
	/// </summary>
	public string? Description { get; set; }

	/// <summary>
	/// Event start date and time. Required.
	/// </summary>
	[Required]
	public DateTime? StartAt { get; set; }

	/// <summary>
	/// Event end date and time. Must be later than <see cref="StartAt"/>.
	/// </summary>
	[Required]
	public DateTime? EndAt { get; set; }
}
