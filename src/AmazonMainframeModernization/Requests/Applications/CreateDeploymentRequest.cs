using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the CreateDeployment operation.
/// </summary>
public sealed record CreateDeploymentRequest
{
    /// <summary>
    /// The application identifier.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsDeploymentsRequest? Body { get; init; }
}
