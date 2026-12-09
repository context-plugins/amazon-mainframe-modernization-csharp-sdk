using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record RestartBatchJobIdentifier
{
    /// <summary>
    /// The executionId from the StartBatchJob response when the job ran for the first time.
    /// </summary>
    [JsonPropertyName("executionId")]
    public required string ExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("jobStepRestartMarker")]
    public required JobStepRestartMarker JobStepRestartMarker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
