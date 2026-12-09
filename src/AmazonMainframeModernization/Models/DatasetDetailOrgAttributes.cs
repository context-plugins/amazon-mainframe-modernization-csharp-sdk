using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DatasetDetailOrgAttributes
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vsam")]
    public VsamDetailAttributes? Vsam { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gdg")]
    public GdgDetailAttributes? Gdg { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("po")]
    public PoDetailAttributes? Po { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ps")]
    public PsDetailAttributes? Ps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
