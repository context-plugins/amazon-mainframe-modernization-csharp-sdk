using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record StartBatchJobResponse
{
    /// <summary>
    /// The unique identifier of this execution of the batch job.
    /// </summary>
    [JsonPropertyName("executionId")]
    public required string ExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
