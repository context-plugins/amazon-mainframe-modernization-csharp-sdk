using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record EngineVersionsSummary
{
    /// <summary>
    /// The type of target platform for the application.
    /// </summary>
    [JsonPropertyName("engineType")]
    public required string EngineType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the engine type used by the application.
    /// </summary>
    [JsonPropertyName("engineVersion")]
    public required string EngineVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
