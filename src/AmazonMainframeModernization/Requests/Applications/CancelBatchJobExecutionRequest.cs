using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the CancelBatchJobExecution operation.
/// </summary>
public sealed record CancelBatchJobExecutionRequest
{
    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The unique identifier of the batch job execution.
    /// </summary>
    public required string ExecutionId { get; init; }

    public ApplicationsBatchJobExecutionsCancelRequest? Body { get; init; }
}
