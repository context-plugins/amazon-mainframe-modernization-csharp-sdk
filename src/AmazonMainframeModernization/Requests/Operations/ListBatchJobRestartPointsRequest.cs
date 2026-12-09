namespace AmazonMainframeModernization.Requests.Operations;

/// <summary>
/// The inputs of the ListBatchJobRestartPoints operation.
/// </summary>
public sealed record ListBatchJobRestartPointsRequest
{
    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The unique identifier of the batch job execution.
    /// </summary>
    public required string ExecutionId { get; init; }

    /// <summary>
    /// The Amazon Web Services Secrets Manager containing user's credentials for authentication and authorization for List Batch Job Restart Points operation.
    /// </summary>
    public string? AuthSecretsManagerArn { get; init; }
}
