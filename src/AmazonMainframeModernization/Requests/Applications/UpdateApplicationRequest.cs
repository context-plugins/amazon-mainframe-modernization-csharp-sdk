using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationRequest
{
    /// <summary>
    /// The unique identifier of the application you want to update.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsRequestUpdateApplication? Body { get; init; }
}
