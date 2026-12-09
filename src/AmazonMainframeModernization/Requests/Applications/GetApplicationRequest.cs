namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the GetApplication operation.
/// </summary>
public sealed record GetApplicationRequest
{
    /// <summary>
    /// The identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }
}
