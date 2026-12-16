<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonMainframeModernization/Api/Operations.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataSetExportTask

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataSetExportTask(CreateDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `CreateDataSetExportTaskResponse`
- **Result**: `Task<ApiResult<CreateDataSetExportTaskResponse, CreateDataSetExportTaskError>> CreateDataSetExportTaskAsResult(CreateDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataSetExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataSetExportTaskRequest` | `src/AmazonMainframeModernization/Requests/Operations/CreateDataSetExportTaskRequest.cs` |
| `ApplicationsDatasetExportTaskRequest` | `src/AmazonMainframeModernization/Models/ApplicationsDatasetExportTaskRequest.cs` |
| `CreateDataSetExportTaskResponse` | `src/AmazonMainframeModernization/Models/CreateDataSetExportTaskResponse.cs` |
| `CreateDataSetExportTaskError` | `src/AmazonMainframeModernization/Errors/CreateDataSetExportTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetDataSetExportTask

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSetExportTask(GetDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `TaskId`
- **Returns**: `GetDataSetExportTaskResponse`
- **Result**: `Task<ApiResult<GetDataSetExportTaskResponse, GetDataSetExportTaskError>> GetDataSetExportTaskAsResult(GetDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataSetExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSetExportTaskRequest` | `src/AmazonMainframeModernization/Requests/Operations/GetDataSetExportTaskRequest.cs` |
| `GetDataSetExportTaskResponse` | `src/AmazonMainframeModernization/Models/GetDataSetExportTaskResponse.cs` |
| `GetDataSetExportTaskError` | `src/AmazonMainframeModernization/Errors/GetDataSetExportTaskError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListBatchJobRestartPoints

- **Auth**: `options.Sigv4`
- **Signature**: `ListBatchJobRestartPoints(ListBatchJobRestartPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `ExecutionId`
- **Query params (wire ← C#)**: `authSecretsManagerArn` ← `AuthSecretsManagerArn`
- **Returns**: `ListBatchJobRestartPointsResponse`
- **Result**: `Task<ApiResult<ListBatchJobRestartPointsResponse, ListBatchJobRestartPointsError>> ListBatchJobRestartPointsAsResult(ListBatchJobRestartPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBatchJobRestartPointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBatchJobRestartPointsRequest` | `src/AmazonMainframeModernization/Requests/Operations/ListBatchJobRestartPointsRequest.cs` |
| `ListBatchJobRestartPointsResponse` | `src/AmazonMainframeModernization/Models/ListBatchJobRestartPointsResponse.cs` |
| `ListBatchJobRestartPointsError` | `src/AmazonMainframeModernization/Errors/ListBatchJobRestartPointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListDataSetExportHistory

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSetExportHistory(ListDataSetExportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDataSetExportHistoryResponse`
- **Result**: `Task<ApiResult<ListDataSetExportHistoryResponse, ListDataSetExportHistoryError>> ListDataSetExportHistoryAsResult(ListDataSetExportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSetExportHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSetExportHistoryRequest` | `src/AmazonMainframeModernization/Requests/Operations/ListDataSetExportHistoryRequest.cs` |
| `ListDataSetExportHistoryResponse` | `src/AmazonMainframeModernization/Models/ListDataSetExportHistoryResponse.cs` |
| `ListDataSetExportHistoryError` | `src/AmazonMainframeModernization/Errors/ListDataSetExportHistoryError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

