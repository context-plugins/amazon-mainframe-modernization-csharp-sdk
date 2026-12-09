using System.Collections.Generic;

namespace AmazonMainframeModernization.Requests.Environments;

/// <summary>
/// The inputs of the ListEnvironments operation.
/// </summary>
public sealed record ListEnvironmentsRequest
{
    /// <summary>
    /// A pagination token to control the number of runtime environments displayed in the list.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of runtime environments to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The names of the runtime environments. Must be unique within the account.
    /// </summary>
    public IReadOnlyList<string>? Names { get; init; }

    /// <summary>
    /// The engine type for the runtime environment.
    /// </summary>
    public string? EngineType { get; init; }
}
