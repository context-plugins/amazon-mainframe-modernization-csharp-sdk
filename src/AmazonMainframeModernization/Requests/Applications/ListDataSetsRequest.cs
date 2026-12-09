namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the ListDataSets operation.
/// </summary>
public sealed record ListDataSetsRequest
{
    /// <summary>
    /// The unique identifier of the application for which you want to list the associated data sets.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous call to this operation. This specifies the next item to return. To return to the beginning of the list, exclude this parameter.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of objects to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The prefix of the data set name, which you can use to filter the list of data sets.
    /// </summary>
    public string? Prefix { get; init; }

    /// <summary>
    /// Filter dataset name matching the specified pattern. Can use * and % as wild cards.
    /// </summary>
    public string? NameFilter { get; init; }
}
