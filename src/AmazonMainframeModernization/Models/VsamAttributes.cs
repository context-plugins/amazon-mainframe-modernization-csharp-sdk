using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record VsamAttributes
{
    /// <summary>
    /// The record format of the data set.
    /// </summary>
    [JsonPropertyName("format")]
    public required string Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The character set used by the data set. Can be ASCII, EBCDIC, or unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encoding")]
    public string? Encoding { get; init; }

    /// <summary>
    /// Indicates whether indexes for this dataset are stored as compressed values. If you have a large data set (typically &amp;gt; 100 Mb), consider setting this flag to True.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compressed")]
    public bool? Compressed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primaryKey")]
    public PrimaryKey? PrimaryKey { get; init; }

    /// <summary>
    /// The alternate key definitions, if any. A legacy dataset might not have any alternate key defined, but if those alternate keys definitions exist, provide them as some applications will make use of them.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateKeys")]
    public IReadOnlyList<AlternateKey>? AlternateKeys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VsamAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Format.ValueEquals(other.Format)
            && Encoding.ValueEquals(other.Encoding)
            && Compressed.ValueEquals(other.Compressed)
            && PrimaryKey.ValueEquals(other.PrimaryKey)
            && AlternateKeys.ValueEquals(other.AlternateKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Format);
        hash.AddValue(Encoding);
        hash.AddValue(Compressed);
        hash.AddValue(PrimaryKey);
        hash.AddValue(AlternateKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
