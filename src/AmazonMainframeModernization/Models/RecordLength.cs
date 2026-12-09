using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record RecordLength
{
    /// <summary>
    /// The minimum record length of a record.
    /// </summary>
    [JsonPropertyName("min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum record length. In case of fixed, both minimum and maximum are the same.
    /// </summary>
    [JsonPropertyName("max")]
    public required int Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
