using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record ListDataSetsResponse
{
    /// <summary>
    /// The list of data sets, containing information including the creation time, the data set name, the data set organization, the data set format, and the last time the data set was referenced or updated.
    /// </summary>
    [JsonPropertyName("dataSets")]
    public required IReadOnlyList<DataSetSummary> DataSets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If there are more items to return, this contains a token that is passed to a subsequent call to this operation to retrieve the next set of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDataSetsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSets.ValueEquals(other.DataSets)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSets);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
