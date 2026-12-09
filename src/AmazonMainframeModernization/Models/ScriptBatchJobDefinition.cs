using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record ScriptBatchJobDefinition
{
    /// <summary>
    /// The name of the script containing the batch job definition.
    /// </summary>
    [JsonPropertyName("scriptName")]
    public required string ScriptName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
