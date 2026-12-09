using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record PsDetailAttributes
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
    [JsonPropertyName("encoding")]
    public required string Encoding
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
