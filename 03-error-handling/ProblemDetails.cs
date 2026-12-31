using System.Text.Json.Serialization;

namespace Project.Domain.Responses;

/// <summary>
/// The standard shape of an error in an HTTP API: RFC 7807, now RFC 9457.
/// The mobile app reads every error the same way, whatever went wrong.
/// </summary>
public class ProblemDetails
{
    /// <summary>
    /// URI reference identifying the problem type
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Short, human-readable summary of the error
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// HTTP status code
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// Detailed explanation of the issue
    /// </summary>
    public string Detail { get; set; } = string.Empty;

    /// <summary>
    /// Endpoint where the error occurred
    /// </summary>
    public string Instance { get; set; } = string.Empty;

    /// <summary>
    /// Additional properties, such as the list of validation errors.
    /// The standard puts them next to the other fields and not inside an "extensions" object.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, object> Extensions { get; set; } = [];
}
