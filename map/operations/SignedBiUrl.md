<!-- Generated file — do not edit; regenerated with the SDK. -->

# SignedBiUrl — operations

Accessor: `client.SignedBiUrl` · Source: `src/AmazonMainframeModernization/Api/SignedBiUrl.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSignedBluinsightsUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetSignedBluinsightsUrl(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetSignedBluinsightsUrlResponse`
- **Result**: `Task<ApiResult<GetSignedBluinsightsUrlResponse, GetSignedBluinsightsUrlError>> GetSignedBluinsightsUrlAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSignedBluinsightsUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSignedBluinsightsUrlResponse` | `src/AmazonMainframeModernization/Models/GetSignedBluinsightsUrlResponse.cs` |
| `GetSignedBluinsightsUrlError` | `src/AmazonMainframeModernization/Errors/GetSignedBluinsightsUrlError.cs` |
| `AccessDeniedException` | `src/AmazonMainframeModernization/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonMainframeModernization/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonMainframeModernization/Models/InternalServerException.cs` |

