using System.ComponentModel.DataAnnotations;

namespace EventManagement.DTOs;

/// <summary>
/// Request body for creating or updating an event.
/// </summary>
public class EventRequest : IValidatableObject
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

	/// <summary>
	/// Validates that <see cref="EndAt"/> is later than <see cref="StartAt"/>.
	/// Required fields are checked by <see cref="RequiredAttribute"/>.
	/// </summary>
	/// <param name="validationContext">Not used.</param>
	/// <returns>Validation errors; empty if the request is valid.</returns>
	public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
	{
		if (StartAt is null || EndAt is null)
			yield break;

		if (EndAt <= StartAt)
			yield return new ValidationResult(
				"EndAt must be later than StartAt.",
				[nameof(EndAt)]);
	}
}
