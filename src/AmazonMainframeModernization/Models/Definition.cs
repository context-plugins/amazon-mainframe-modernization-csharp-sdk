using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record Definition
{
    /// <summary>
    /// The S3 bucket that contains the application definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Location")]
    public string? S3Location { get; init; }

    /// <summary>
    /// The content of the application definition. This is a JSON object that contains the resource configuration/definitions that identify an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
