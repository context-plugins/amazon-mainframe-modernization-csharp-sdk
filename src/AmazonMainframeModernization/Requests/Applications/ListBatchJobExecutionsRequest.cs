using System;
using System.Collections.Generic;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the ListBatchJobExecutions operation.
/// </summary>
public sealed record ListBatchJobExecutionsRequest
{
    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// A pagination token to control the number of batch job executions displayed in the list.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of batch job executions to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The unique identifier of each batch job execution.
    /// </summary>
    public IReadOnlyList<string>? ExecutionIds { get; init; }

    /// <summary>
    /// The name of each batch job execution.
    /// </summary>
    public string? JobName { get; init; }

    /// <summary>
    /// The status of the batch job executions.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// The time after which the batch job executions started.
    /// </summary>
    public DateTimeOffset? StartedAfter { get; init; }

    /// <summary>
    /// The time before the batch job executions started.
    /// </summary>
    public DateTimeOffset? StartedBefore { get; init; }
}
