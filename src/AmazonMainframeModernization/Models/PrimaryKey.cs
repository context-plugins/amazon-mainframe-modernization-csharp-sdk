using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record PrimaryKey
{
    /// <summary>
    /// A name for the Primary Key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A positive integer value representing the offset to mark the start of the primary key in the record byte array.
    /// </summary>
    [JsonPropertyName("offset")]
    public required int Offset { get; init; }

    /// <summary>
    /// A strictly positive integer value representing the length of the primary key.
    /// </summary>
    [JsonPropertyName("length")]
    public required int Length { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
