using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the StartBatchJob operation.
/// </summary>
public sealed record StartBatchJobRequest
{
    /// <summary>
    /// The unique identifier of the application associated with this batch job.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsBatchJobRequest? Body { get; init; }
}
