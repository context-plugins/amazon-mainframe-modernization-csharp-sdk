using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record DataSetExportSummary
{
    /// <summary>
    /// The total number of data set exports.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// The number of data set exports that have succeeded.
    /// </summary>
    [JsonPropertyName("succeeded")]
    public required int Succeeded { get; init; }

    /// <summary>
    /// The number of data set exports that have failed.
    /// </summary>
    [JsonPropertyName("failed")]
    public required int Failed { get; init; }

    /// <summary>
    /// The number of data set exports that are pending.
    /// </summary>
    [JsonPropertyName("pending")]
    public required int Pending { get; init; }

    /// <summary>
    /// The number of data set exports that are in progress.
    /// </summary>
    [JsonPropertyName("inProgress")]
    public required int InProgress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
