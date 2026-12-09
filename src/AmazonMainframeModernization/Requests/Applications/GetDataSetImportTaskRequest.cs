namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the GetDataSetImportTask operation.
/// </summary>
public sealed record GetDataSetImportTaskRequest
{
    /// <summary>
    /// The application identifier.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The task identifier returned by the CreateDataSetImportTask operation.
    /// </summary>
    public required string TaskId { get; init; }
}
