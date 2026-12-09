using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record JobStepRestartMarker
{
    /// <summary>
    /// The step name that a batch job was restarted from.
    /// </summary>
    [JsonPropertyName("fromStep")]
    public required string FromStep
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The procedure step name that a batch job was restarted from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fromProcStep")]
    public string? FromProcStep { get; init; }

    /// <summary>
    /// The step name that a batch job was restarted to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toStep")]
    public string? ToStep { get; init; }

    /// <summary>
    /// The procedure step name that a batch job was restarted to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toProcStep")]
    public string? ToProcStep { get; init; }

    /// <summary>
    /// Skip selected step and issue a restart from immediate successor step for an Amazon Web Services Blu Age application batch job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepCheckpoint")]
    public int? StepCheckpoint { get; init; }

    /// <summary>
    /// The step-level checkpoint timestamp (creation or last modification) for an Amazon Web Services Blu Age application batch job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skip")]
    public bool? Skip { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
