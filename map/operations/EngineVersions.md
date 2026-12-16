<!-- Generated file — do not edit; regenerated with the SDK. -->

# EngineVersions — operations

Accessor: `client.EngineVersions` · Source: `src/AmazonMainframeModernization/Api/EngineVersions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListEngineVersions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEngineVersions(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `engineType` ← `EngineType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListEngineVersionsResponse`
- **Result**: `Task<ApiResult<ListEngineVersionsResponse, ListEngineVersionsError>> ListEngineVersionsAsResult(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEngineVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEngineVersionsRequest` | `src/AmazonMainframeModernization/Requests/EngineVersions/ListEngineVersionsRequest.cs` |
| `ListEngineVersionsResponse` | `src/AmazonMainframeModernization/Models/ListEngineVersionsResponse.cs` |
| `ListEngineVersionsError` | `src/AmazonMainframeModernization/Errors/ListEngineVersionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

