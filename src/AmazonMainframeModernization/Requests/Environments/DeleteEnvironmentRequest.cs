namespace AmazonMainframeModernization.Requests.Environments;

/// <summary>
/// The inputs of the DeleteEnvironment operation.
/// </summary>
public sealed record DeleteEnvironmentRequest
{
    /// <summary>
    /// The unique identifier of the runtime environment you want to delete.
    /// </summary>
    public required string EnvironmentId { get; init; }
}
