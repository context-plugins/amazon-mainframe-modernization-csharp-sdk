using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Operations;

/// <summary>
/// The inputs of the CreateDataSetExportTask operation.
/// </summary>
public sealed record CreateDataSetExportTaskRequest
{
    /// <summary>
    /// The unique identifier of the application for which you want to export data sets.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsDatasetExportTaskRequest? Body { get; init; }
}
