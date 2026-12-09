using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record DataSetExportConfig
{
    /// <summary>
    /// The Amazon S3 location of the data sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Location")]
    public string? S3Location { get; init; }

    /// <summary>
    /// The data sets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataSets")]
    public IReadOnlyList<DataSetExportItem>? DataSets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataSetExportConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S3Location.ValueEquals(other.S3Location)
            && DataSets.ValueEquals(other.DataSets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S3Location);
        hash.AddValue(DataSets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
