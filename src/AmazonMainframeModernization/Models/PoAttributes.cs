using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record PoAttributes
{
    /// <summary>
    /// The format of the data set records.
    /// </summary>
    [JsonPropertyName("format")]
    public required string Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The character set encoding of the data set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encoding")]
    public string? Encoding { get; init; }

    /// <summary>
    /// An array containing one or more filename extensions, allowing you to specify which files to be included as PDS member.
    /// </summary>
    [JsonPropertyName("memberFileExtensions")]
    public required IReadOnlyList<string> MemberFileExtensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PoAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Format.ValueEquals(other.Format)
            && Encoding.ValueEquals(other.Encoding)
            && MemberFileExtensions.ValueEquals(other.MemberFileExtensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Format);
        hash.AddValue(Encoding);
        hash.AddValue(MemberFileExtensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
