namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the ListApplicationVersions operation.
/// </summary>
public sealed record ListApplicationVersionsRequest
{
    /// <summary>
    /// The unique identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous call to this operation. This specifies the next item to return. To return to the beginning of the list, exclude this parameter.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of application versions to return.
    /// </summary>
    public int? MaxResults { get; init; }
}
