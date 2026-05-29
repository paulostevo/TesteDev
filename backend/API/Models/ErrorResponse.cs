namespace API.Models;

/// <summary>
/// Standard error response returned by the API.
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Human-readable error message.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Validation errors grouped by field name.
    /// </summary>
    public Dictionary<string, string[]>? Errors { get; set; }
}
