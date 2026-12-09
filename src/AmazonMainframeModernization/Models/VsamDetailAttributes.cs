using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record VsamDetailAttributes
{
    /// <summary>
    /// The character set used by the data set. Can be ASCII, EBCDIC, or unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encoding")]
    public string? Encoding { get; init; }

    /// <summary>
    /// The record format of the data set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordFormat")]
    public string? RecordFormat { get; init; }

    /// <summary>
    /// Indicates whether indexes for this dataset are stored as compressed values. If you have a large data set (typically &amp;gt; 100 Mb), consider setting this flag to True.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compressed")]
    public bool? Compressed { get; init; }

    /// <summary>
    /// If set to True, enforces loading the data set into cache before it’s used by the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cacheAtStartup")]
    public bool? CacheAtStartup { get; init; }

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

    public virtual bool Equals(VsamDetailAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Encoding.ValueEquals(other.Encoding)
            && RecordFormat.ValueEquals(other.RecordFormat)
            && Compressed.ValueEquals(other.Compressed)
            && CacheAtStartup.ValueEquals(other.CacheAtStartup)
            && PrimaryKey.ValueEquals(other.PrimaryKey)
            && AlternateKeys.ValueEquals(other.AlternateKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Encoding);
        hash.AddValue(RecordFormat);
        hash.AddValue(Compressed);
        hash.AddValue(CacheAtStartup);
        hash.AddValue(PrimaryKey);
        hash.AddValue(AlternateKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
