
namespace EventManagement.Models;

/// <summary>
/// Event entity used by the service layer.
/// </summary>
public class Event
{
	public required Guid Id { get; init; }
	public required string Title { get; set; }
	public string? Description { get; set; }
	public required DateTime StartAt { get; set; }
	public required DateTime EndAt { get; set; }
}
