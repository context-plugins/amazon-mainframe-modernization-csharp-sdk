using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record GetSignedBluinsightsUrlResponse
{
    /// <summary>
    /// Single sign-on AWS Blu Insights URL.
    /// </summary>
    [JsonPropertyName("signedBiUrl")]
    public required string SignedBiUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
