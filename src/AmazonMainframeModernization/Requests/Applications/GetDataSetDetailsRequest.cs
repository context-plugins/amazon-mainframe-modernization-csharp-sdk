namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the GetDataSetDetails operation.
/// </summary>
public sealed record GetDataSetDetailsRequest
{
    /// <summary>
    /// The unique identifier of the application that this data set is associated with.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The name of the data set.
    /// </summary>
    public required string DataSetName { get; init; }
}
