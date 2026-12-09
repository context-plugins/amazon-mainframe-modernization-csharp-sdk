using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Requests.Applications;

/// <summary>
/// The inputs of the CreateDataSetImportTask operation.
/// </summary>
public sealed record CreateDataSetImportTaskRequest
{
    /// <summary>
    /// The unique identifier of the application for which you want to import data sets.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsDatasetImportTaskRequest? Body { get; init; }
}
