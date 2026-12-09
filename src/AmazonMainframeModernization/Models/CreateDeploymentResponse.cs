using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record CreateDeploymentResponse
{
    /// <summary>
    /// The unique identifier of the deployment.
    /// </summary>
    [JsonPropertyName("deploymentId")]
    public required string DeploymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
