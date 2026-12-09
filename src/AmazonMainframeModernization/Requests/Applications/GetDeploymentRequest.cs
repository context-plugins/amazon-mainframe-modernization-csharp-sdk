namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the GetDeployment operation.
/// </summary>
public sealed record GetDeploymentRequest
{
    /// <summary>
    /// The unique identifier for the deployment.
    /// </summary>
    public required string DeploymentId { get; init; }

    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }
}
