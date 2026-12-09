using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record DeploymentSummary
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

    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the runtime environment.
    /// </summary>
    [JsonPropertyName("environmentId")]
    public required string EnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the application.
    /// </summary>
    [JsonPropertyName("applicationVersion")]
    public required int ApplicationVersion { get; init; }

    /// <summary>
    /// The current status of the deployment.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the deployment was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The reason for the reported status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
