using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record HighAvailabilityConfig
{
    /// <summary>
    /// The number of instances in a high availability configuration. The minimum possible value is 1 and the maximum is 100.
    /// </summary>
    [JsonPropertyName("desiredCapacity")]
    public required int DesiredCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
