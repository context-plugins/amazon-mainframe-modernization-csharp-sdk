namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the StartApplication operation.
/// </summary>
public sealed record StartApplicationRequest
{
    /// <summary>
    /// The unique identifier of the application you want to start.
    /// </summary>
    public required string ApplicationId { get; init; }
}
