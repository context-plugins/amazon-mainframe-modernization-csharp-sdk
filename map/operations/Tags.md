<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonMainframeModernization/Api/Tags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonMainframeModernization/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonMainframeModernization/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonMainframeModernization/Errors/ListTagsForResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonMainframeModernization/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonMainframeModernization/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonMainframeModernization/Errors/TagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonMainframeModernization/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonMainframeModernization/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonMainframeModernization/Errors/UntagResourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonMainframeModernization/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonMainframeModernization/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

