using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonMainframeModernization.Core;
using AmazonMainframeModernization.Core.Exceptions;
using AmazonMainframeModernization.Core.Extensions;
using AmazonMainframeModernization.Core.Models;
using AmazonMainframeModernization.Core.Request;
using AmazonMainframeModernization.Core.Response;
using AmazonMainframeModernization.Errors;
using AmazonMainframeModernization.Models;
using AmazonMainframeModernization.Requests.Applications;

namespace AmazonMainframeModernization.Api;

public sealed class Applications
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Applications(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Batch Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelBatchJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels the running of a specific batch job execution.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CancelBatchJobExecution(CancelBatchJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/batch-job-executions/{executionId}/cancel"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("executionId", request.ExecutionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelBatchJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Batch Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="CancelBatchJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Cancels the running of a specific batch job execution.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelBatchJobExecutionError>> CancelBatchJobExecutionAsResult(CancelBatchJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/batch-job-executions/{executionId}/cancel"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("executionId", request.ExecutionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CancelBatchJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new application with given parameters. Requires an existing runtime environment and application definition file.
    /// </remarks>
    public Task<CreateApplicationResponse> CreateApplication(CreateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApplicationResponse>(),
            CreateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateApplicationResponse"/> of <see cref="CreateApplicationError"/> instance.</returns>
    /// <remarks>
    /// Creates a new application with given parameters. Requires an existing runtime environment and application definition file.
    /// </remarks>
    public Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApplicationResponse>(),
            CreateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Set Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataSetImportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataSetImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a data set import task for a specific application.
    /// </remarks>
    public Task<CreateDataSetImportTaskResponse> CreateDataSetImportTask(CreateDataSetImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/dataset-import-task"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSetImportTaskResponse>(),
            CreateDataSetImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Set Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDataSetImportTaskResponse"/> of <see cref="CreateDataSetImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Starts a data set import task for a specific application.
    /// </remarks>
    public Task<ApiResult<CreateDataSetImportTaskResponse, CreateDataSetImportTaskError>> CreateDataSetImportTaskAsResult(CreateDataSetImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/dataset-import-task"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSetImportTaskResponse>(),
            CreateDataSetImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDeploymentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDeploymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and starts a deployment to deploy an application into a runtime environment.
    /// </remarks>
    public Task<CreateDeploymentResponse> CreateDeployment(CreateDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/deployments"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDeploymentResponse>(),
            CreateDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDeploymentResponse"/> of <see cref="CreateDeploymentError"/> instance.</returns>
    /// <remarks>
    /// Creates and starts a deployment to deploy an application into a runtime environment.
    /// </remarks>
    public Task<ApiResult<CreateDeploymentResponse, CreateDeploymentError>> CreateDeploymentAsResult(CreateDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/deployments"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDeploymentResponse>(),
            CreateDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specific application. You cannot delete a running application.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteApplication(DeleteApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteApplicationError"/> instance.</returns>
    /// <remarks>
    /// Deletes a specific application. You cannot delete a running application.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application From Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApplicationFromEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a specific application from the specific runtime environment where it was previously deployed. You cannot delete a runtime environment using DeleteEnvironment if any application has ever been deployed to it. This API removes the association of the application with the runtime environment so you can delete the environment smoothly.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteApplicationFromEnvironment(DeleteApplicationFromEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/environment/{environmentId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("environmentId", request.EnvironmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationFromEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application From Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteApplicationFromEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Deletes a specific application from the specific runtime environment where it was previously deployed. You cannot delete a runtime environment using DeleteEnvironment if any application has ever been deployed to it. This API removes the association of the application with the runtime environment so you can delete the environment smoothly.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationFromEnvironmentError>> DeleteApplicationFromEnvironmentAsResult(DeleteApplicationFromEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/environment/{environmentId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("environmentId", request.EnvironmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationFromEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes the details of a specific application.
    /// </remarks>
    public Task<GetApplicationResponse> GetApplication(GetApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationResponse>(),
            GetApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetApplicationResponse"/> of <see cref="GetApplicationError"/> instance.</returns>
    /// <remarks>
    /// Describes the details of a specific application.
    /// </remarks>
    public Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationResponse>(),
            GetApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetApplicationVersionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApplicationVersionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns details about a specific version of a specific application.
    /// </remarks>
    public Task<GetApplicationVersionResponse> GetApplicationVersion(GetApplicationVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/versions/{applicationVersion}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("applicationVersion", request.ApplicationVersion),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationVersionResponse>(),
            GetApplicationVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application Version
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetApplicationVersionResponse"/> of <see cref="GetApplicationVersionError"/> instance.</returns>
    /// <remarks>
    /// Returns details about a specific version of a specific application.
    /// </remarks>
    public Task<ApiResult<GetApplicationVersionResponse, GetApplicationVersionError>> GetApplicationVersionAsResult(GetApplicationVersionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/versions/{applicationVersion}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("applicationVersion", request.ApplicationVersion),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationVersionResponse>(),
            GetApplicationVersionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Batch Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetBatchJobExecutionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBatchJobExecutionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of a specific batch job execution for a specific application.
    /// </remarks>
    public Task<GetBatchJobExecutionResponse> GetBatchJobExecution(GetBatchJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/batch-job-executions/{executionId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("executionId", request.ExecutionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBatchJobExecutionResponse>(),
            GetBatchJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Batch Job Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetBatchJobExecutionResponse"/> of <see cref="GetBatchJobExecutionError"/> instance.</returns>
    /// <remarks>
    /// Gets the details of a specific batch job execution for a specific application.
    /// </remarks>
    public Task<ApiResult<GetBatchJobExecutionResponse, GetBatchJobExecutionError>> GetBatchJobExecutionAsResult(GetBatchJobExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/batch-job-executions/{executionId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("executionId", request.ExecutionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetBatchJobExecutionResponse>(),
            GetBatchJobExecutionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSetDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSetDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the details of a specific data set.
    /// </remarks>
    public Task<GetDataSetDetailsResponse> GetDataSetDetails(GetDataSetDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/datasets/{dataSetName}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("dataSetName", request.DataSetName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetDetailsResponse>(),
            GetDataSetDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDataSetDetailsResponse"/> of <see cref="GetDataSetDetailsError"/> instance.</returns>
    /// <remarks>
    /// Gets the details of a specific data set.
    /// </remarks>
    public Task<ApiResult<GetDataSetDetailsResponse, GetDataSetDetailsError>> GetDataSetDetailsAsResult(GetDataSetDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/datasets/{dataSetName}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("dataSetName", request.DataSetName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetDetailsResponse>(),
            GetDataSetDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSetImportTaskResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSetImportTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the status of a data set import task initiated with the CreateDataSetImportTask operation.
    /// </remarks>
    public Task<GetDataSetImportTaskResponse> GetDataSetImportTask(GetDataSetImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/dataset-import-tasks/{taskId}"),
            [new TemplateParam("applicationId", request.ApplicationId), new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetImportTaskResponse>(),
            GetDataSetImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set Import Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDataSetImportTaskResponse"/> of <see cref="GetDataSetImportTaskError"/> instance.</returns>
    /// <remarks>
    /// Gets the status of a data set import task initiated with the CreateDataSetImportTask operation.
    /// </remarks>
    public Task<ApiResult<GetDataSetImportTaskResponse, GetDataSetImportTaskError>> GetDataSetImportTaskAsResult(GetDataSetImportTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/dataset-import-tasks/{taskId}"),
            [new TemplateParam("applicationId", request.ApplicationId), new TemplateParam("taskId", request.TaskId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetImportTaskResponse>(),
            GetDataSetImportTaskError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDeploymentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDeploymentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets details of a specific deployment with a given deployment identifier.
    /// </remarks>
    public Task<GetDeploymentResponse> GetDeployment(GetDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/deployments/{deploymentId}"),
            [
                new TemplateParam("deploymentId", request.DeploymentId),
                new TemplateParam("applicationId", request.ApplicationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDeploymentResponse>(),
            GetDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Deployment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDeploymentResponse"/> of <see cref="GetDeploymentError"/> instance.</returns>
    /// <remarks>
    /// Gets details of a specific deployment with a given deployment identifier.
    /// </remarks>
    public Task<ApiResult<GetDeploymentResponse, GetDeploymentError>> GetDeploymentAsResult(GetDeploymentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/deployments/{deploymentId}"),
            [
                new TemplateParam("deploymentId", request.DeploymentId),
                new TemplateParam("applicationId", request.ApplicationId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDeploymentResponse>(),
            GetDeploymentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Application Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApplicationVersionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApplicationVersionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the application versions for a specific application.
    /// </remarks>
    public Task<ListApplicationVersionsResponse> ListApplicationVersions(ListApplicationVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/versions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationVersionsResponse>(),
            ListApplicationVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Application Versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListApplicationVersionsResponse"/> of <see cref="ListApplicationVersionsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of the application versions for a specific application.
    /// </remarks>
    public Task<ApiResult<ListApplicationVersionsResponse, ListApplicationVersionsError>> ListApplicationVersionsAsResult(ListApplicationVersionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/versions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationVersionsResponse>(),
            ListApplicationVersionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApplicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApplicationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the applications associated with a specific Amazon Web Services account. You can provide the unique identifier of a specific runtime environment in a query parameter to see all applications associated with that environment.
    /// </remarks>
    public Task<ListApplicationsResponse> ListApplications(ListApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("names", request.Names),
                new Param("environmentId", request.EnvironmentId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationsResponse>(),
            ListApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListApplicationsResponse"/> of <see cref="ListApplicationsError"/> instance.</returns>
    /// <remarks>
    /// Lists the applications associated with a specific Amazon Web Services account. You can provide the unique identifier of a specific runtime environment in a query parameter to see all applications associated with that environment.
    /// </remarks>
    public Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("names", request.Names),
                new Param("environmentId", request.EnvironmentId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationsResponse>(),
            ListApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Job Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBatchJobDefinitionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBatchJobDefinitionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists all the available batch job definitions based on the batch job resources uploaded during the application creation. You can use the batch job definitions in the list to start a batch job.
    /// </remarks>
    public Task<ListBatchJobDefinitionsResponse> ListBatchJobDefinitions(ListBatchJobDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/batch-job-definitions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("prefix", request.Prefix),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchJobDefinitionsResponse>(),
            ListBatchJobDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Job Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBatchJobDefinitionsResponse"/> of <see cref="ListBatchJobDefinitionsError"/> instance.</returns>
    /// <remarks>
    /// Lists all the available batch job definitions based on the batch job resources uploaded during the application creation. You can use the batch job definitions in the list to start a batch job.
    /// </remarks>
    public Task<ApiResult<ListBatchJobDefinitionsResponse, ListBatchJobDefinitionsError>> ListBatchJobDefinitionsAsResult(ListBatchJobDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/batch-job-definitions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("prefix", request.Prefix),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchJobDefinitionsResponse>(),
            ListBatchJobDefinitionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Job Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListBatchJobExecutionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBatchJobExecutionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists historical, current, and scheduled batch job executions for a specific application.
    /// </remarks>
    public Task<ListBatchJobExecutionsResponse> ListBatchJobExecutions(ListBatchJobExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/batch-job-executions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("executionIds", request.ExecutionIds),
                new Param("jobName", request.JobName),
                new Param("status", request.Status),
                new Param("startedAfter", request.StartedAfter?.ToIso8601()),
                new Param("startedBefore", request.StartedBefore?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchJobExecutionsResponse>(),
            ListBatchJobExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Batch Job Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListBatchJobExecutionsResponse"/> of <see cref="ListBatchJobExecutionsError"/> instance.</returns>
    /// <remarks>
    /// Lists historical, current, and scheduled batch job executions for a specific application.
    /// </remarks>
    public Task<ApiResult<ListBatchJobExecutionsResponse, ListBatchJobExecutionsError>> ListBatchJobExecutionsAsResult(ListBatchJobExecutionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/batch-job-executions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("executionIds", request.ExecutionIds),
                new Param("jobName", request.JobName),
                new Param("status", request.Status),
                new Param("startedAfter", request.StartedAfter?.ToIso8601()),
                new Param("startedBefore", request.StartedBefore?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListBatchJobExecutionsResponse>(),
            ListBatchJobExecutionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Set Import History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSetImportHistoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSetImportHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the data set imports for the specified application.
    /// </remarks>
    public Task<ListDataSetImportHistoryResponse> ListDataSetImportHistory(ListDataSetImportHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/dataset-import-tasks"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetImportHistoryResponse>(),
            ListDataSetImportHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Set Import History
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataSetImportHistoryResponse"/> of <see cref="ListDataSetImportHistoryError"/> instance.</returns>
    /// <remarks>
    /// Lists the data set imports for the specified application.
    /// </remarks>
    public Task<ApiResult<ListDataSetImportHistoryResponse, ListDataSetImportHistoryError>> ListDataSetImportHistoryAsResult(ListDataSetImportHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/dataset-import-tasks"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetImportHistoryResponse>(),
            ListDataSetImportHistoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the data sets imported for a specific application. In Amazon Web Services Mainframe Modernization, data sets are associated with applications deployed on runtime environments. This is known as importing data sets. Currently, Amazon Web Services Mainframe Modernization can import data sets into catalogs using CreateDataSetImportTask.
    /// </remarks>
    public Task<ListDataSetsResponse> ListDataSets(ListDataSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/datasets"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("prefix", request.Prefix),
                new Param("nameFilter", request.NameFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetsResponse>(),
            ListDataSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataSetsResponse"/> of <see cref="ListDataSetsError"/> instance.</returns>
    /// <remarks>
    /// Lists the data sets imported for a specific application. In Amazon Web Services Mainframe Modernization, data sets are associated with applications deployed on runtime environments. This is known as importing data sets. Currently, Amazon Web Services Mainframe Modernization can import data sets into catalogs using CreateDataSetImportTask.
    /// </remarks>
    public Task<ApiResult<ListDataSetsResponse, ListDataSetsError>> ListDataSetsAsResult(ListDataSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/datasets"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("prefix", request.Prefix),
                new Param("nameFilter", request.NameFilter),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetsResponse>(),
            ListDataSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Deployments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDeploymentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDeploymentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all deployments of a specific application. A deployment is a combination of a specific application and a specific version of that application. Each deployment is mapped to a particular application version.
    /// </remarks>
    public Task<ListDeploymentsResponse> ListDeployments(ListDeploymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/deployments"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDeploymentsResponse>(),
            ListDeploymentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Deployments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDeploymentsResponse"/> of <see cref="ListDeploymentsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all deployments of a specific application. A deployment is a combination of a specific application and a specific version of that application. Each deployment is mapped to a particular application version.
    /// </remarks>
    public Task<ApiResult<ListDeploymentsResponse, ListDeploymentsError>> ListDeploymentsAsResult(ListDeploymentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/deployments"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDeploymentsResponse>(),
            ListDeploymentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts an application that is currently stopped.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StartApplication(StartApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/start"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StartApplicationError"/> instance.</returns>
    /// <remarks>
    /// Starts an application that is currently stopped.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartApplicationError>> StartApplicationAsResult(StartApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/start"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StartApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Batch Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartBatchJobResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartBatchJobError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a batch job and returns the unique identifier of this execution of the batch job. The associated application must be running in order to start the batch job.
    /// </remarks>
    public Task<StartBatchJobResponse> StartBatchJob(StartBatchJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/batch-job"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartBatchJobResponse>(),
            StartBatchJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Batch Job
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartBatchJobResponse"/> of <see cref="StartBatchJobError"/> instance.</returns>
    /// <remarks>
    /// Starts a batch job and returns the unique identifier of this execution of the batch job. The associated application must be running in order to start the batch job.
    /// </remarks>
    public Task<ApiResult<StartBatchJobResponse, StartBatchJobError>> StartBatchJobAsResult(StartBatchJobRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/batch-job"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartBatchJobResponse>(),
            StartBatchJobError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a running application.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> StopApplication(StopApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/stop"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="StopApplicationError"/> instance.</returns>
    /// <remarks>
    /// Stops a running application.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopApplicationError>> StopApplicationAsResult(StopApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/stop"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            StopApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an application and creates a new version.
    /// </remarks>
    public Task<UpdateApplicationResponse> UpdateApplication(UpdateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApplicationResponse>(),
            UpdateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateApplicationResponse"/> of <see cref="UpdateApplicationError"/> instance.</returns>
    /// <remarks>
    /// Updates an application and creates a new version.
    /// </remarks>
    public Task<ApiResult<UpdateApplicationResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApplicationResponse>(),
            UpdateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
