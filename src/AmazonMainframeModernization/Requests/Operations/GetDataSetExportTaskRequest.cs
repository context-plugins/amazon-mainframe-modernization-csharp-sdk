namespace AmazonMainframeModernization.Requests.Operations;

/// <summary>
/// The inputs of the GetDataSetExportTask operation.
/// </summary>
public sealed record GetDataSetExportTaskRequest
{
    /// <summary>
    /// The application identifier.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The task identifier returned by the CreateDataSetExportTask operation.
    /// </summary>
    public required string TaskId { get; init; }
}
