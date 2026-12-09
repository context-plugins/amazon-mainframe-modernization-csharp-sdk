using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Environments;

/// <summary>
/// The inputs of the CreateEnvironment operation.
/// </summary>
public sealed record CreateEnvironmentRequest
{
    public EnvironmentsRequest? Body { get; init; }
}
