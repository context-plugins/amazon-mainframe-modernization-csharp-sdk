namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the GetApplicationVersion operation.
/// </summary>
public sealed record GetApplicationVersionRequest
{
    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The specific version of the application.
    /// </summary>
    public required int ApplicationVersion { get; init; }
}
