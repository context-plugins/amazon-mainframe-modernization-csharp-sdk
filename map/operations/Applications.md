<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AmazonMainframeModernization/Api/Applications.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelBatchJobExecution

- **Auth**: `options.Sigv4`
- **Signature**: `CancelBatchJobExecution(CancelBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `ExecutionId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, CancelBatchJobExecutionError>> CancelBatchJobExecutionAsResult(CancelBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelBatchJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelBatchJobExecutionRequest` | `src/AmazonMainframeModernization/Requests/Applications/CancelBatchJobExecutionRequest.cs` |
| `ApplicationsBatchJobExecutionsCancelRequest` | `src/AmazonMainframeModernization/Models/ApplicationsBatchJobExecutionsCancelRequest.cs` |
| `CancelBatchJobExecutionError` | `src/AmazonMainframeModernization/Errors/CancelBatchJobExecutionError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### CreateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApplicationResponse`
- **Result**: `Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/AmazonMainframeModernization/Requests/Applications/CreateApplicationRequest.cs` |
| `ApplicationsRequest` | `src/AmazonMainframeModernization/Models/ApplicationsRequest.cs` |
| `CreateApplicationResponse` | `src/AmazonMainframeModernization/Models/CreateApplicationResponse.cs` |
| `CreateApplicationError` | `src/AmazonMainframeModernization/Errors/CreateApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### CreateDataSetImportTask

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataSetImportTask(CreateDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `CreateDataSetImportTaskResponse`
- **Result**: `Task<ApiResult<CreateDataSetImportTaskResponse, CreateDataSetImportTaskError>> CreateDataSetImportTaskAsResult(CreateDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataSetImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataSetImportTaskRequest` | `src/AmazonMainframeModernization/Requests/Applications/CreateDataSetImportTaskRequest.cs` |
| `ApplicationsDatasetImportTaskRequest` | `src/AmazonMainframeModernization/Models/ApplicationsDatasetImportTaskRequest.cs` |
| `CreateDataSetImportTaskResponse` | `src/AmazonMainframeModernization/Models/CreateDataSetImportTaskResponse.cs` |
| `CreateDataSetImportTaskError` | `src/AmazonMainframeModernization/Errors/CreateDataSetImportTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### CreateDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `CreateDeploymentResponse`
- **Result**: `Task<ApiResult<CreateDeploymentResponse, CreateDeploymentError>> CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeploymentRequest` | `src/AmazonMainframeModernization/Requests/Applications/CreateDeploymentRequest.cs` |
| `ApplicationsDeploymentsRequest` | `src/AmazonMainframeModernization/Models/ApplicationsDeploymentsRequest.cs` |
| `CreateDeploymentResponse` | `src/AmazonMainframeModernization/Models/CreateDeploymentResponse.cs` |
| `CreateDeploymentError` | `src/AmazonMainframeModernization/Errors/CreateDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### DeleteApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/AmazonMainframeModernization/Requests/Applications/DeleteApplicationRequest.cs` |
| `DeleteApplicationError` | `src/AmazonMainframeModernization/Errors/DeleteApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### DeleteApplicationFromEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationFromEnvironment(DeleteApplicationFromEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `EnvironmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationFromEnvironmentError>> DeleteApplicationFromEnvironmentAsResult(DeleteApplicationFromEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationFromEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationFromEnvironmentRequest` | `src/AmazonMainframeModernization/Requests/Applications/DeleteApplicationFromEnvironmentRequest.cs` |
| `DeleteApplicationFromEnvironmentError` | `src/AmazonMainframeModernization/Errors/DeleteApplicationFromEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetApplication

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `GetApplicationResponse`
- **Result**: `Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRequest` | `src/AmazonMainframeModernization/Requests/Applications/GetApplicationRequest.cs` |
| `GetApplicationResponse` | `src/AmazonMainframeModernization/Models/GetApplicationResponse.cs` |
| `GetApplicationError` | `src/AmazonMainframeModernization/Errors/GetApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetApplicationVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplicationVersion(GetApplicationVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `ApplicationVersion`
- **Returns**: `GetApplicationVersionResponse`
- **Result**: `Task<ApiResult<GetApplicationVersionResponse, GetApplicationVersionError>> GetApplicationVersionAsResult(GetApplicationVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationVersionRequest` | `src/AmazonMainframeModernization/Requests/Applications/GetApplicationVersionRequest.cs` |
| `GetApplicationVersionResponse` | `src/AmazonMainframeModernization/Models/GetApplicationVersionResponse.cs` |
| `GetApplicationVersionError` | `src/AmazonMainframeModernization/Errors/GetApplicationVersionError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetBatchJobExecution

- **Auth**: `options.Sigv4`
- **Signature**: `GetBatchJobExecution(GetBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `ExecutionId`
- **Returns**: `GetBatchJobExecutionResponse`
- **Result**: `Task<ApiResult<GetBatchJobExecutionResponse, GetBatchJobExecutionError>> GetBatchJobExecutionAsResult(GetBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBatchJobExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchJobExecutionRequest` | `src/AmazonMainframeModernization/Requests/Applications/GetBatchJobExecutionRequest.cs` |
| `GetBatchJobExecutionResponse` | `src/AmazonMainframeModernization/Models/GetBatchJobExecutionResponse.cs` |
| `GetBatchJobExecutionError` | `src/AmazonMainframeModernization/Errors/GetBatchJobExecutionError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetDataSetDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSetDetails(GetDataSetDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `DataSetName`
- **Returns**: `GetDataSetDetailsResponse`
- **Result**: `Task<ApiResult<GetDataSetDetailsResponse, GetDataSetDetailsError>> GetDataSetDetailsAsResult(GetDataSetDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataSetDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetExecutionTimeoutException([NotNullWhen(true)] out ExecutionTimeoutException? value)` [504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSetDetailsRequest` | `src/AmazonMainframeModernization/Requests/Applications/GetDataSetDetailsRequest.cs` |
| `GetDataSetDetailsResponse` | `src/AmazonMainframeModernization/Models/GetDataSetDetailsResponse.cs` |
| `GetDataSetDetailsError` | `src/AmazonMainframeModernization/Errors/GetDataSetDetailsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonMainframeModernization/Models/ServiceUnavailableException.cs` |
| `ExecutionTimeoutException` | `src/AmazonMainframeModernization/Models/ExecutionTimeoutException.cs` |

### GetDataSetImportTask

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSetImportTask(GetDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `TaskId`
- **Returns**: `GetDataSetImportTaskResponse`
- **Result**: `Task<ApiResult<GetDataSetImportTaskResponse, GetDataSetImportTaskError>> GetDataSetImportTaskAsResult(GetDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataSetImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSetImportTaskRequest` | `src/AmazonMainframeModernization/Requests/Applications/GetDataSetImportTaskRequest.cs` |
| `GetDataSetImportTaskResponse` | `src/AmazonMainframeModernization/Models/GetDataSetImportTaskResponse.cs` |
| `GetDataSetImportTaskError` | `src/AmazonMainframeModernization/Errors/GetDataSetImportTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetDeployment

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeployment(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DeploymentId`, `ApplicationId`
- **Returns**: `GetDeploymentResponse`
- **Result**: `Task<ApiResult<GetDeploymentResponse, GetDeploymentError>> GetDeploymentAsResult(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeploymentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeploymentRequest` | `src/AmazonMainframeModernization/Requests/Applications/GetDeploymentRequest.cs` |
| `GetDeploymentResponse` | `src/AmazonMainframeModernization/Models/GetDeploymentResponse.cs` |
| `GetDeploymentError` | `src/AmazonMainframeModernization/Errors/GetDeploymentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListApplicationVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplicationVersions(ListApplicationVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListApplicationVersionsResponse`
- **Result**: `Task<ApiResult<ListApplicationVersionsResponse, ListApplicationVersionsError>> ListApplicationVersionsAsResult(ListApplicationVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationVersionsRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListApplicationVersionsRequest.cs` |
| `ListApplicationVersionsResponse` | `src/AmazonMainframeModernization/Models/ListApplicationVersionsResponse.cs` |
| `ListApplicationVersionsError` | `src/AmazonMainframeModernization/Errors/ListApplicationVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `names` ← `Names`, `environmentId` ← `EnvironmentId`
- **Returns**: `ListApplicationsResponse`
- **Result**: `Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListApplicationsRequest.cs` |
| `ListApplicationsResponse` | `src/AmazonMainframeModernization/Models/ListApplicationsResponse.cs` |
| `ListApplicationsError` | `src/AmazonMainframeModernization/Errors/ListApplicationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListBatchJobDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `ListBatchJobDefinitions(ListBatchJobDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `prefix` ← `Prefix`
- **Returns**: `ListBatchJobDefinitionsResponse`
- **Result**: `Task<ApiResult<ListBatchJobDefinitionsResponse, ListBatchJobDefinitionsError>> ListBatchJobDefinitionsAsResult(ListBatchJobDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBatchJobDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBatchJobDefinitionsRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListBatchJobDefinitionsRequest.cs` |
| `ListBatchJobDefinitionsResponse` | `src/AmazonMainframeModernization/Models/ListBatchJobDefinitionsResponse.cs` |
| `ListBatchJobDefinitionsError` | `src/AmazonMainframeModernization/Errors/ListBatchJobDefinitionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListBatchJobExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListBatchJobExecutions(ListBatchJobExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `executionIds` ← `ExecutionIds`, `jobName` ← `JobName`, `status` ← `Status`, `startedAfter` ← `StartedAfter`, `startedBefore` ← `StartedBefore`
- **Returns**: `ListBatchJobExecutionsResponse`
- **Result**: `Task<ApiResult<ListBatchJobExecutionsResponse, ListBatchJobExecutionsError>> ListBatchJobExecutionsAsResult(ListBatchJobExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBatchJobExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBatchJobExecutionsRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListBatchJobExecutionsRequest.cs` |
| `ListBatchJobExecutionsResponse` | `src/AmazonMainframeModernization/Models/ListBatchJobExecutionsResponse.cs` |
| `ListBatchJobExecutionsError` | `src/AmazonMainframeModernization/Errors/ListBatchJobExecutionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListDataSetImportHistory

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSetImportHistory(ListDataSetImportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataSetImportHistoryResponse`
- **Result**: `Task<ApiResult<ListDataSetImportHistoryResponse, ListDataSetImportHistoryError>> ListDataSetImportHistoryAsResult(ListDataSetImportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSetImportHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSetImportHistoryRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListDataSetImportHistoryRequest.cs` |
| `ListDataSetImportHistoryResponse` | `src/AmazonMainframeModernization/Models/ListDataSetImportHistoryResponse.cs` |
| `ListDataSetImportHistoryError` | `src/AmazonMainframeModernization/Errors/ListDataSetImportHistoryError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListDataSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSets(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `prefix` ← `Prefix`, `nameFilter` ← `NameFilter`
- **Returns**: `ListDataSetsResponse`
- **Result**: `Task<ApiResult<ListDataSetsResponse, ListDataSetsError>> ListDataSetsAsResult(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value)` [503] · `TryGetExecutionTimeoutException([NotNullWhen(true)] out ExecutionTimeoutException? value)` [504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSetsRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListDataSetsRequest.cs` |
| `ListDataSetsResponse` | `src/AmazonMainframeModernization/Models/ListDataSetsResponse.cs` |
| `ListDataSetsError` | `src/AmazonMainframeModernization/Errors/ListDataSetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |
| `ServiceUnavailableException` | `src/AmazonMainframeModernization/Models/ServiceUnavailableException.cs` |
| `ExecutionTimeoutException` | `src/AmazonMainframeModernization/Models/ExecutionTimeoutException.cs` |

### ListDeployments

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeployments(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDeploymentsResponse`
- **Result**: `Task<ApiResult<ListDeploymentsResponse, ListDeploymentsError>> ListDeploymentsAsResult(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeploymentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeploymentsRequest` | `src/AmazonMainframeModernization/Requests/Applications/ListDeploymentsRequest.cs` |
| `ListDeploymentsResponse` | `src/AmazonMainframeModernization/Models/ListDeploymentsResponse.cs` |
| `ListDeploymentsError` | `src/AmazonMainframeModernization/Errors/ListDeploymentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### StartApplication

- **Auth**: `options.Sigv4`
- **Signature**: `StartApplication(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartApplicationError>> StartApplicationAsResult(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartApplicationRequest` | `src/AmazonMainframeModernization/Requests/Applications/StartApplicationRequest.cs` |
| `StartApplicationError` | `src/AmazonMainframeModernization/Errors/StartApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### StartBatchJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartBatchJob(StartBatchJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `StartBatchJobResponse`
- **Result**: `Task<ApiResult<StartBatchJobResponse, StartBatchJobError>> StartBatchJobAsResult(StartBatchJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartBatchJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartBatchJobRequest` | `src/AmazonMainframeModernization/Requests/Applications/StartBatchJobRequest.cs` |
| `ApplicationsBatchJobRequest` | `src/AmazonMainframeModernization/Models/ApplicationsBatchJobRequest.cs` |
| `StartBatchJobResponse` | `src/AmazonMainframeModernization/Models/StartBatchJobResponse.cs` |
| `StartBatchJobError` | `src/AmazonMainframeModernization/Errors/StartBatchJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### StopApplication

- **Auth**: `options.Sigv4`
- **Signature**: `StopApplication(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopApplicationError>> StopApplicationAsResult(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopApplicationRequest` | `src/AmazonMainframeModernization/Requests/Applications/StopApplicationRequest.cs` |
| `ApplicationsStopRequest` | `src/AmazonMainframeModernization/Models/ApplicationsStopRequest.cs` |
| `StopApplicationError` | `src/AmazonMainframeModernization/Errors/StopApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### UpdateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `UpdateApplicationResponse`
- **Result**: `Task<ApiResult<UpdateApplicationResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/AmazonMainframeModernization/Requests/Applications/UpdateApplicationRequest.cs` |
| `ApplicationsRequestUpdateApplication` | `src/AmazonMainframeModernization/Models/ApplicationsRequestUpdateApplication.cs` |
| `UpdateApplicationResponse` | `src/AmazonMainframeModernization/Models/UpdateApplicationResponse.cs` |
| `UpdateApplicationError` | `src/AmazonMainframeModernization/Errors/UpdateApplicationError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

