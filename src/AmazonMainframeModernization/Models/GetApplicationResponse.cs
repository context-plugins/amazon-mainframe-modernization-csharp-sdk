using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record GetApplicationResponse
{
    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The identifier of the application.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the application.
    /// </summary>
    [JsonPropertyName("applicationArn")]
    public required string ApplicationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the application.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("latestVersion")]
    public required ApplicationVersionSummary LatestVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deployedVersion")]
    public DeployedVersionSummary? DeployedVersion { get; init; }

    /// <summary>
    /// The type of the target platform for the application.
    /// </summary>
    [JsonPropertyName("engineType")]
    public required string EngineType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of log summaries. Each log summary includes the log type as well as the log group identifier. These are CloudWatch logs. Amazon Web Services Mainframe Modernization pushes the application log to CloudWatch under the customer's account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logGroups")]
    public IReadOnlyList<LogGroupSummary>? LogGroups { get; init; }

    /// <summary>
    /// The timestamp when this application was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The timestamp when you last started the application. Null until the application runs for the first time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStartTime")]
    public DateTimeOffset? LastStartTime { get; init; }

    /// <summary>
    /// A list of tags associated with the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The identifier of the runtime environment where you want to deploy the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentId")]
    public string? EnvironmentId { get; init; }

    /// <summary>
    /// Returns the Amazon Resource Names (ARNs) of the target groups that are attached to the network load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetGroupArns")]
    public IReadOnlyList<string>? TargetGroupArns { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the network load balancer listener created in your Amazon Web Services account. Amazon Web Services Mainframe Modernization creates this listener for you the first time you deploy an application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerArns")]
    public IReadOnlyList<string>? ListenerArns { get; init; }

    /// <summary>
    /// The port associated with the network load balancer listener created in your Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("listenerPorts")]
    public IReadOnlyList<int>? ListenerPorts { get; init; }

    /// <summary>
    /// The public DNS name of the load balancer created in your Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerDnsName")]
    public string? LoadBalancerDnsName { get; init; }

    /// <summary>
    /// The reason for the reported status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The identifier of a customer managed key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the role associated with the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetApplicationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ApplicationId.ValueEquals(other.ApplicationId)
            && ApplicationArn.ValueEquals(other.ApplicationArn)
            && Status.ValueEquals(other.Status)
            && LatestVersion.ValueEquals(other.LatestVersion)
            && DeployedVersion.ValueEquals(other.DeployedVersion)
            && EngineType.ValueEquals(other.EngineType)
            && LogGroups.ValueEquals(other.LogGroups)
            && CreationTime.ValueEquals(other.CreationTime)
            && LastStartTime.ValueEquals(other.LastStartTime)
            && Tags.ValueEquals(other.Tags)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
            && TargetGroupArns.ValueEquals(other.TargetGroupArns)
            && ListenerArns.ValueEquals(other.ListenerArns)
            && ListenerPorts.ValueEquals(other.ListenerPorts)
            && LoadBalancerDnsName.ValueEquals(other.LoadBalancerDnsName)
            && StatusReason.ValueEquals(other.StatusReason)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ApplicationId);
        hash.AddValue(ApplicationArn);
        hash.AddValue(Status);
        hash.AddValue(LatestVersion);
        hash.AddValue(DeployedVersion);
        hash.AddValue(EngineType);
        hash.AddValue(LogGroups);
        hash.AddValue(CreationTime);
        hash.AddValue(LastStartTime);
        hash.AddValue(Tags);
        hash.AddValue(EnvironmentId);
        hash.AddValue(TargetGroupArns);
        hash.AddValue(ListenerArns);
        hash.AddValue(ListenerPorts);
        hash.AddValue(LoadBalancerDnsName);
        hash.AddValue(StatusReason);
        hash.AddValue(KmsKeyId);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
