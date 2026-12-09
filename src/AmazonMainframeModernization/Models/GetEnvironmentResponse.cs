using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record GetEnvironmentResponse
{
    /// <summary>
    /// The name of the runtime environment. Must be unique within the account.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the runtime environment.
    /// </summary>
    [JsonPropertyName("environmentArn")]
    public required string EnvironmentArn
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
    /// The type of instance underlying the runtime environment.
    /// </summary>
    [JsonPropertyName("instanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the runtime environment. If the Amazon Web Services Mainframe Modernization environment is missing a connection to the customer owned dependent resource, the status will be Unhealthy.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target platform for the runtime environment.
    /// </summary>
    [JsonPropertyName("engineType")]
    public required string EngineType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the runtime engine.
    /// </summary>
    [JsonPropertyName("engineVersion")]
    public required string EngineVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier for the VPC used with this runtime environment.
    /// </summary>
    [JsonPropertyName("vpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifiers of the subnets assigned to this runtime environment.
    /// </summary>
    [JsonPropertyName("subnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifiers of the security groups assigned to this runtime environment.
    /// </summary>
    [JsonPropertyName("securityGroupIds")]
    public required IReadOnlyList<string> SecurityGroupIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the runtime environment was created.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The storage configurations defined for the runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageConfigurations")]
    public IReadOnlyList<StorageConfiguration>? StorageConfigurations { get; init; }

    /// <summary>
    /// The tags defined for this runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("highAvailabilityConfig")]
    public HighAvailabilityConfig? HighAvailabilityConfig { get; init; }

    /// <summary>
    /// Whether applications running in this runtime environment are publicly accessible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publiclyAccessible")]
    public bool? PubliclyAccessible { get; init; }

    /// <summary>
    /// The number of instances included in the runtime environment. A standalone runtime environment has a maximum of one instance. Currently, a high availability runtime environment has a maximum of two instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actualCapacity")]
    public int? ActualCapacity { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the load balancer used with the runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancerArn")]
    public string? LoadBalancerArn { get; init; }

    /// <summary>
    /// The reason for the reported status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The maintenance window for the runtime environment. If you don't provide a value for the maintenance window, the service assigns a random value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredMaintenanceWindow")]
    public string? PreferredMaintenanceWindow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pendingMaintenance")]
    public PendingMaintenance? PendingMaintenance { get; init; }

    /// <summary>
    /// The identifier of a customer managed key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The network type supported by the runtime environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkType")]
    public string? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEnvironmentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && EnvironmentArn.ValueEquals(other.EnvironmentArn)
            && EnvironmentId.ValueEquals(other.EnvironmentId)
            && InstanceType.ValueEquals(other.InstanceType)
            && Status.ValueEquals(other.Status)
            && EngineType.ValueEquals(other.EngineType)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && CreationTime.ValueEquals(other.CreationTime)
            && StorageConfigurations.ValueEquals(other.StorageConfigurations)
            && Tags.ValueEquals(other.Tags)
            && HighAvailabilityConfig.ValueEquals(other.HighAvailabilityConfig)
            && PubliclyAccessible.ValueEquals(other.PubliclyAccessible)
            && ActualCapacity.ValueEquals(other.ActualCapacity)
            && LoadBalancerArn.ValueEquals(other.LoadBalancerArn)
            && StatusReason.ValueEquals(other.StatusReason)
            && PreferredMaintenanceWindow.ValueEquals(other.PreferredMaintenanceWindow)
            && PendingMaintenance.ValueEquals(other.PendingMaintenance)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(EnvironmentArn);
        hash.AddValue(EnvironmentId);
        hash.AddValue(InstanceType);
        hash.AddValue(Status);
        hash.AddValue(EngineType);
        hash.AddValue(EngineVersion);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(CreationTime);
        hash.AddValue(StorageConfigurations);
        hash.AddValue(Tags);
        hash.AddValue(HighAvailabilityConfig);
        hash.AddValue(PubliclyAccessible);
        hash.AddValue(ActualCapacity);
        hash.AddValue(LoadBalancerArn);
        hash.AddValue(StatusReason);
        hash.AddValue(PreferredMaintenanceWindow);
        hash.AddValue(PendingMaintenance);
        hash.AddValue(KmsKeyId);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
