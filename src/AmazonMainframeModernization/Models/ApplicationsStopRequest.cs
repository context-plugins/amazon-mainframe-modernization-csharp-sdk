using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record ApplicationsStopRequest
{
    /// <summary>
    /// Stopping an application process can take a long time. Setting this parameter to true lets you force stop the application so you don't need to wait until the process finishes to apply another action on the application. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forceStop")]
    public bool? ForceStop { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
