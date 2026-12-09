using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record DataSetImportTask
{
    /// <summary>
    /// The identifier of the data set import task.
    /// </summary>
    [JsonPropertyName("taskId")]
    public required string TaskId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the data set import task.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("summary")]
    public required DataSetImportSummary Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If dataset import failed, the failure reason will show here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
