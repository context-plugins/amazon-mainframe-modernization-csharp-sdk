using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record ListBatchJobDefinitionsResponse
{
    /// <summary>
    /// The list of batch job definitions.
    /// </summary>
    [JsonPropertyName("batchJobDefinitions")]
    public required IReadOnlyList<BatchJobDefinition> BatchJobDefinitions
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

    public virtual bool Equals(ListBatchJobDefinitionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchJobDefinitions.ValueEquals(other.BatchJobDefinitions)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchJobDefinitions);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
