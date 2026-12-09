namespace AmazonMainframeModernization.Requests.Environments;

/// <summary>
/// The inputs of the DeleteApplicationFromEnvironment2 operation.
/// </summary>
public sealed record DeleteApplicationFromEnvironment2Request
{
    /// <summary>
    /// The unique identifier of the application you want to delete.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The unique identifier of the runtime environment where the application was previously deployed.
    /// </summary>
    public required string EnvironmentId { get; init; }
}
