namespace AmazonMainframeModernization.Requests.EngineVersions;

/// <summary>
/// The inputs of the ListEngineVersions operation.
/// </summary>
public sealed record ListEngineVersionsRequest
{
    /// <summary>
    /// The type of target platform.
    /// </summary>
    public string? EngineType { get; init; }

    /// <summary>
    /// A pagination token returned from a previous call to this operation. This specifies the next item to return. To return to the beginning of the list, exclude this parameter.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects to return.
    /// </summary>
    public int? MaxResults { get; init; }
}
