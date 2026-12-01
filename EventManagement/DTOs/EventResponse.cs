
namespace EventManagement.DTOs;

/// <summary>
/// Event data returned to the client.
/// </summary>
public record EventResponse
{
	public required Guid Id { get; init; }
	public required string Title { get; init; }
	public string? Description { get; init; }
	public required DateTime StartAt { get; init; }
	public required DateTime EndAt { get; init; }
}