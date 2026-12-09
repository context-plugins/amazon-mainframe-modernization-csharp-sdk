using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Environments;

/// <summary>
/// The inputs of the UpdateEnvironment operation.
/// </summary>
public sealed record UpdateEnvironmentRequest
{
    /// <summary>
    /// The unique identifier of the runtime environment that you want to update.
    /// </summary>
    public required string EnvironmentId { get; init; }

    public EnvironmentsRequestUpdateEnvironment? Body { get; init; }
}
