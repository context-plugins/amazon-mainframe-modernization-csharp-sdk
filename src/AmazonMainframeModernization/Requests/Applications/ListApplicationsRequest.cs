using System.Collections.Generic;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    /// <summary>
    /// A pagination token to control the number of applications displayed in the list.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of applications to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The names of the applications.
    /// </summary>
    public IReadOnlyList<string>? Names { get; init; }

    /// <summary>
    /// The unique identifier of the runtime environment where the applications are deployed.
    /// </summary>
    public string? EnvironmentId { get; init; }
}
