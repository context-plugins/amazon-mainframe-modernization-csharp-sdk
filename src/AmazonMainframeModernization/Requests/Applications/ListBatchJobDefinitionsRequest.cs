namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the ListBatchJobDefinitions operation.
/// </summary>
public sealed record ListBatchJobDefinitionsRequest
{
    /// <summary>
    /// The identifier of the application.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous call to this operation. This specifies the next item to return. To return to the beginning of the list, exclude this parameter.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of batch job definitions to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If the batch job definition is a FileBatchJobDefinition, the prefix allows you to search on the file names of FileBatchJobDefinitions.
    /// </summary>
    public string? Prefix { get; init; }
}
