using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record ApplicationsBatchJobRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("batchJobIdentifier")]
    public required BatchJobIdentifier BatchJobIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The collection of batch job parameters. For details about limits for keys and values, see Coding variables in JCL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobParams")]
    public IReadOnlyDictionary<string, string>? JobParams
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The Amazon Web Services Secrets Manager containing user's credentials for authentication and authorization for Start Batch Job execution operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authSecretsManagerArn")]
    public string? AuthSecretsManagerArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationsBatchJobRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BatchJobIdentifier.ValueEquals(other.BatchJobIdentifier)
            && JobParams.ValueEquals(other.JobParams)
            && AuthSecretsManagerArn.ValueEquals(other.AuthSecretsManagerArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BatchJobIdentifier);
        hash.AddValue(JobParams);
        hash.AddValue(AuthSecretsManagerArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
