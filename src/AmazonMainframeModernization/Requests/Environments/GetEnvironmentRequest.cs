namespace AmazonMainframeModernization.Requests.Environments;

/// <summary>
/// The inputs of the GetEnvironment operation.
/// </summary>
public sealed record GetEnvironmentRequest
{
    /// <summary>
    /// The unique identifier of the runtime environment.
    /// </summary>
    public required string EnvironmentId { get; init; }
}
