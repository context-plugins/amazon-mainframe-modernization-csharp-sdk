using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record ListEnvironmentsResponse
{
    /// <summary>
    /// Returns a list of summary details for all the runtime environments in your account.
    /// </summary>
    [JsonPropertyName("environments")]
    public required IReadOnlyList<EnvironmentSummary> Environments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A pagination token that's returned when the response doesn't contain all the runtime environments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListEnvironmentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Environments.ValueEquals(other.Environments)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Environments);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
