<!-- Generated file — do not edit; regenerated with the SDK. -->

# Environments — operations

Accessor: `client.Environments` · Source: `src/AmazonMainframeModernization/Api/Environments.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEnvironment(CreateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEnvironmentResponse`
- **Result**: `Task<ApiResult<CreateEnvironmentResponse, CreateEnvironmentError>> CreateEnvironmentAsResult(CreateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEnvironmentRequest` | `src/AmazonMainframeModernization/Requests/Environments/CreateEnvironmentRequest.cs` |
| `EnvironmentsRequest` | `src/AmazonMainframeModernization/Models/EnvironmentsRequest.cs` |
| `CreateEnvironmentResponse` | `src/AmazonMainframeModernization/Models/CreateEnvironmentResponse.cs` |
| `CreateEnvironmentError` | `src/AmazonMainframeModernization/Errors/CreateEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### DeleteApplicationFromEnvironment2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplicationFromEnvironment2(DeleteApplicationFromEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `EnvironmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationFromEnvironment2Error>> DeleteApplicationFromEnvironment2AsResult(DeleteApplicationFromEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationFromEnvironment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationFromEnvironment2Request` | `src/AmazonMainframeModernization/Requests/Environments/DeleteApplicationFromEnvironment2Request.cs` |
| `DeleteApplicationFromEnvironment2Error` | `src/AmazonMainframeModernization/Errors/DeleteApplicationFromEnvironment2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### DeleteEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEnvironment(DeleteEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EnvironmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteEnvironmentError>> DeleteEnvironmentAsResult(DeleteEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEnvironmentRequest` | `src/AmazonMainframeModernization/Requests/Environments/DeleteEnvironmentRequest.cs` |
| `DeleteEnvironmentError` | `src/AmazonMainframeModernization/Errors/DeleteEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### GetEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `GetEnvironment(GetEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EnvironmentId`
- **Returns**: `GetEnvironmentResponse`
- **Result**: `Task<ApiResult<GetEnvironmentResponse, GetEnvironmentError>> GetEnvironmentAsResult(GetEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEnvironmentRequest` | `src/AmazonMainframeModernization/Requests/Environments/GetEnvironmentRequest.cs` |
| `GetEnvironmentResponse` | `src/AmazonMainframeModernization/Models/GetEnvironmentResponse.cs` |
| `GetEnvironmentError` | `src/AmazonMainframeModernization/Errors/GetEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### ListEnvironments

- **Auth**: `options.Sigv4`
- **Signature**: `ListEnvironments(ListEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `names` ← `Names`, `engineType` ← `EngineType`
- **Returns**: `ListEnvironmentsResponse`
- **Result**: `Task<ApiResult<ListEnvironmentsResponse, ListEnvironmentsError>> ListEnvironmentsAsResult(ListEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEnvironmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEnvironmentsRequest` | `src/AmazonMainframeModernization/Requests/Environments/ListEnvironmentsRequest.cs` |
| `ListEnvironmentsResponse` | `src/AmazonMainframeModernization/Models/ListEnvironmentsResponse.cs` |
| `ListEnvironmentsError` | `src/AmazonMainframeModernization/Errors/ListEnvironmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### UpdateEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEnvironment(UpdateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EnvironmentId`
- **Returns**: `UpdateEnvironmentResponse`
- **Result**: `Task<ApiResult<UpdateEnvironmentResponse, UpdateEnvironmentError>> UpdateEnvironmentAsResult(UpdateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEnvironmentRequest` | `src/AmazonMainframeModernization/Requests/Environments/UpdateEnvironmentRequest.cs` |
| `EnvironmentsRequestUpdateEnvironment` | `src/AmazonMainframeModernization/Models/EnvironmentsRequestUpdateEnvironment.cs` |
| `UpdateEnvironmentResponse` | `src/AmazonMainframeModernization/Models/UpdateEnvironmentResponse.cs` |
| `UpdateEnvironmentError` | `src/AmazonMainframeModernization/Errors/UpdateEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonMainframeModernization/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

