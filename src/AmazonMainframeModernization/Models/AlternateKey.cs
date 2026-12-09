using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record AlternateKey
{
    /// <summary>
    /// The name of the alternate key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A positive integer value representing the offset to mark the start of the alternate key part in the record byte array.
    /// </summary>
    [JsonPropertyName("offset")]
    public required int Offset { get; init; }

    /// <summary>
    /// A strictly positive integer value representing the length of the alternate key.
    /// </summary>
    [JsonPropertyName("length")]
    public required int Length { get; init; }

    /// <summary>
    /// Indicates whether the alternate key values are supposed to be unique for the given data set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowDuplicates")]
    public bool? AllowDuplicates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
