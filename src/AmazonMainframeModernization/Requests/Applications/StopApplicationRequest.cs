using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the StopApplication operation.
/// </summary>
public sealed record StopApplicationRequest
{
    /// <summary>
    /// The unique identifier of the application you want to stop.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsStopRequest? Body { get; init; }
}
