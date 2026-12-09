using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record LogGroupSummary
{
    /// <summary>
    /// The type of log.
    /// </summary>
    [JsonPropertyName("logType")]
    public required string LogType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the log group.
    /// </summary>
    [JsonPropertyName("logGroupName")]
    public required string LogGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
