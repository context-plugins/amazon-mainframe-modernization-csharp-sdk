using System;
using System.Text.Json.Serialization;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization.Models;

public record JobStep
{
    /// <summary>
    /// The number of a step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepNumber")]
    public int? StepNumber { get; init; }

    /// <summary>
    /// The name of a step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepName")]
    public string? StepName { get; init; }

    /// <summary>
    /// The number of a procedure step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("procStepNumber")]
    public int? ProcStepNumber { get; init; }

    /// <summary>
    /// The name of a procedure step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("procStepName")]
    public string? ProcStepName { get; init; }

    /// <summary>
    /// The condition code of a step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepCondCode")]
    public string? StepCondCode { get; init; }

    /// <summary>
    /// Specifies if a step can be restarted or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepRestartable")]
    public bool? StepRestartable { get; init; }

    /// <summary>
    /// A registered step-level checkpoint identifier that can be used for restarting an Amazon Web Services Blu Age application batch job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepCheckpoint")]
    public int? StepCheckpoint { get; init; }

    /// <summary>
    /// The step-level checkpoint status for an Amazon Web Services Blu Age application batch job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepCheckpointStatus")]
    public string? StepCheckpointStatus { get; init; }

    /// <summary>
    /// The step-level checkpoint status for an Amazon Web Services Blu Age application batch job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepCheckpointTime")]
    public DateTimeOffset? StepCheckpointTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
