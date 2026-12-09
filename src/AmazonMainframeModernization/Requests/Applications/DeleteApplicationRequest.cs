namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationRequest
{
    /// <summary>
    /// The unique identifier of the application you want to delete.
    /// </summary>
    public required string ApplicationId { get; init; }
}
