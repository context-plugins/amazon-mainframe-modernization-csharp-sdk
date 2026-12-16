using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonMainframeModernization.Core;
using AmazonMainframeModernization.Core.Exceptions;
using AmazonMainframeModernization.Core.Models;
using AmazonMainframeModernization.Core.Request;
using AmazonMainframeModernization.Core.Response;
using AmazonMainframeModernization.Errors;
using AmazonMainframeModernization.Models;
using AmazonMainframeModernization.Requests.Operations;

namespace AmazonMainframeModernization.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Set Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataSetExportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataSetExportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a data set export task for a specific application.
    /// </remarks>
    public Task<CreateDataSetExportTaskResponse> CreateDataSetExportTask(CreateDataSetExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/dataset-export-task"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSetExportTaskResponse>(),
            CreateDataSetExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Set Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDataSetExportTaskResponse"/> of <see cref="CreateDataSetExportTaskError"/> instance.</returns>
    /// <remarks>
    /// Starts a data set export task for a specific application.
    /// </remarks>
    public Task<ApiResult<CreateDataSetExportTaskResponse, CreateDataSetExportTaskError>> CreateDataSetExportTaskAsResult(CreateDataSetExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/dataset-export-task"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSetExportTaskResponse>(),
            CreateDataSetExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSetExportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSetExportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the status of a data set import task initiated with the CreateDataSetExportTask operation.
    /// </remarks>
    public Task<GetDataSetExportTaskResponse> GetDataSetExportTask(GetDataSetExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/dataset-export-tasks/{taskId}"),
            [new TemplateParam("applicationId", request.ApplicationId), new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetExportTaskResponse>(),
            GetDataSetExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set Export Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDataSetExportTaskResponse"/> of <see cref="GetDataSetExportTaskError"/> instance.</returns>
    /// <remarks>
    /// Gets the status of a data set import task initiated with the CreateDataSetExportTask operation.
    /// </remarks>
    public Task<ApiResult<GetDataSetExportTaskResponse, GetDataSetExportTaskError>> GetDataSetExportTaskAsResult(GetDataSetExportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/dataset-export-tasks/{taskId}"),
            [new TemplateParam("applicationId", request.ApplicationId), new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetExportTaskResponse>(),
            GetDataSetExportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Job Restart Points
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBatchJobRestartPointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBatchJobRestartPointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the job steps for a JCL file to restart a batch job. This is only applicable for Micro Focus engine with versions 8.0.6 and above.
    /// </remarks>
    public Task<ListBatchJobRestartPointsResponse> ListBatchJobRestartPoints(ListBatchJobRestartPointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/batch-job-executions/{executionId}/steps"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("executionId", request.ExecutionId),
            ],
            [new Param("authSecretsManagerArn", request.AuthSecretsManagerArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchJobRestartPointsResponse>(),
            ListBatchJobRestartPointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Job Restart Points
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBatchJobRestartPointsResponse"/> of <see cref="ListBatchJobRestartPointsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the job steps for a JCL file to restart a batch job. This is only applicable for Micro Focus engine with versions 8.0.6 and above.
    /// </remarks>
    public Task<ApiResult<ListBatchJobRestartPointsResponse, ListBatchJobRestartPointsError>> ListBatchJobRestartPointsAsResult(ListBatchJobRestartPointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/batch-job-executions/{executionId}/steps"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("executionId", request.ExecutionId),
            ],
            [new Param("authSecretsManagerArn", request.AuthSecretsManagerArn)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchJobRestartPointsResponse>(),
            ListBatchJobRestartPointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Set Export History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSetExportHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSetExportHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the data set exports for the specified application.
    /// </remarks>
    public Task<ListDataSetExportHistoryResponse> ListDataSetExportHistory(ListDataSetExportHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/dataset-export-tasks"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetExportHistoryResponse>(),
            ListDataSetExportHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Set Export History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataSetExportHistoryResponse"/> of <see cref="ListDataSetExportHistoryError"/> instance.</returns>
    /// <remarks>
    /// Lists the data set exports for the specified application.
    /// </remarks>
    public Task<ApiResult<ListDataSetExportHistoryResponse, ListDataSetExportHistoryError>> ListDataSetExportHistoryAsResult(ListDataSetExportHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/dataset-export-tasks"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetExportHistoryResponse>(),
            ListDataSetExportHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
