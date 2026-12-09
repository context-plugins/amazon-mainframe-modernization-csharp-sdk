namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the GetBatchJobExecution operation.
/// </summary>
public sealed record GetBatchJobExecutionRequest
{
    /// <summary>
    /// The identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The unique identifier of the batch job execution.
    /// </summary>
    public required string ExecutionId { get; init; }
}
