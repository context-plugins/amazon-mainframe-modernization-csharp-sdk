# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonMainframeModernizationClient](src/AmazonMainframeModernization/AmazonMainframeModernizationClient.cs)

## Applications

> Source: [Applications](src/AmazonMainframeModernization/Api/Applications.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CancelBatchJobExecution(CancelBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the running of a specific batch job execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CancelBatchJobExecution(new CancelBatchJobExecutionRequest
    {
        ApplicationId = "some example string",
        ExecutionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CancelBatchJobExecutionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.CancelBatchJobExecutionAsResult(new CancelBatchJobExecutionRequest
{
    ApplicationId = "some example string",
    ExecutionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelBatchJobExecutionRequest](src/AmazonMainframeModernization/Requests/Applications/CancelBatchJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[CancelBatchJobExecutionError](src/AmazonMainframeModernization/Errors/CancelBatchJobExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, CancelBatchJobExecutionError&gt;&gt; CancelBatchJobExecutionAsResult(CancelBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateApplicationResponse&gt; CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new application with given parameters. Requires an existing runtime environment and application definition file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateApplication(new CreateApplicationRequest());
    // TODO: Handle 'response' of type CreateApplicationResponse
}
catch (ApiException<CreateApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.CreateApplicationAsResult(new CreateApplicationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateApplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApplicationRequest](src/AmazonMainframeModernization/Requests/Applications/CreateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateApplicationResponse](src/AmazonMainframeModernization/Models/CreateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[CreateApplicationError](src/AmazonMainframeModernization/Errors/CreateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateApplicationResponse, CreateApplicationError&gt;&gt; CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDataSetImportTaskResponse&gt; CreateDataSetImportTask(CreateDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a data set import task for a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateDataSetImportTask(new CreateDataSetImportTaskRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDataSetImportTaskResponse
}
catch (ApiException<CreateDataSetImportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.CreateDataSetImportTaskAsResult(new CreateDataSetImportTaskRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDataSetImportTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataSetImportTaskRequest](src/AmazonMainframeModernization/Requests/Applications/CreateDataSetImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataSetImportTaskResponse](src/AmazonMainframeModernization/Models/CreateDataSetImportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[CreateDataSetImportTaskError](src/AmazonMainframeModernization/Errors/CreateDataSetImportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDataSetImportTaskResponse, CreateDataSetImportTaskError&gt;&gt; CreateDataSetImportTaskAsResult(CreateDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateDeploymentResponse&gt; CreateDeployment(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates and starts a deployment to deploy an application into a runtime environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.CreateDeployment(new CreateDeploymentRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDeploymentResponse
}
catch (ApiException<CreateDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.CreateDeploymentAsResult(new CreateDeploymentRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDeploymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDeploymentRequest](src/AmazonMainframeModernization/Requests/Applications/CreateDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDeploymentResponse](src/AmazonMainframeModernization/Models/CreateDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[CreateDeploymentError](src/AmazonMainframeModernization/Errors/CreateDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDeploymentResponse, CreateDeploymentError&gt;&gt; CreateDeploymentAsResult(CreateDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific application. You cannot delete a running application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DeleteApplication(new DeleteApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.DeleteApplicationAsResult(new DeleteApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationRequest](src/AmazonMainframeModernization/Requests/Applications/DeleteApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationError](src/AmazonMainframeModernization/Errors/DeleteApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteApplicationError&gt;&gt; DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplicationFromEnvironment(DeleteApplicationFromEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific application from the specific runtime environment where it was previously deployed. You cannot delete a runtime environment using DeleteEnvironment if any application has ever been deployed to it. This API removes the association of the application with the runtime environment so you can delete the environment smoothly.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.DeleteApplicationFromEnvironment(
        new DeleteApplicationFromEnvironmentRequest
        {
            ApplicationId = "some example string",
            EnvironmentId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationFromEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.DeleteApplicationFromEnvironmentAsResult(
    new DeleteApplicationFromEnvironmentRequest
    {
        ApplicationId = "some example string",
        EnvironmentId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationFromEnvironmentRequest](src/AmazonMainframeModernization/Requests/Applications/DeleteApplicationFromEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationFromEnvironmentError](src/AmazonMainframeModernization/Errors/DeleteApplicationFromEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteApplicationFromEnvironmentError&gt;&gt; DeleteApplicationFromEnvironmentAsResult(DeleteApplicationFromEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetApplicationResponse&gt; GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the details of a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApplication(new GetApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type GetApplicationResponse
}
catch (ApiException<GetApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetApplicationAsResult(new GetApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetApplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationRequest](src/AmazonMainframeModernization/Requests/Applications/GetApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetApplicationResponse](src/AmazonMainframeModernization/Models/GetApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetApplicationError](src/AmazonMainframeModernization/Errors/GetApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetApplicationResponse, GetApplicationError&gt;&gt; GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetApplicationVersionResponse&gt; GetApplicationVersion(GetApplicationVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about a specific version of a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetApplicationVersion(new GetApplicationVersionRequest
    {
        ApplicationId = "some example string",
        ApplicationVersion = 1,
    });
    // TODO: Handle 'response' of type GetApplicationVersionResponse
}
catch (ApiException<GetApplicationVersionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetApplicationVersionAsResult(new GetApplicationVersionRequest
{
    ApplicationId = "some example string",
    ApplicationVersion = 1,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetApplicationVersionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetApplicationVersionRequest](src/AmazonMainframeModernization/Requests/Applications/GetApplicationVersionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetApplicationVersionResponse](src/AmazonMainframeModernization/Models/GetApplicationVersionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetApplicationVersionError](src/AmazonMainframeModernization/Errors/GetApplicationVersionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetApplicationVersionResponse, GetApplicationVersionError&gt;&gt; GetApplicationVersionAsResult(GetApplicationVersionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBatchJobExecutionResponse&gt; GetBatchJobExecution(GetBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a specific batch job execution for a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetBatchJobExecution(new GetBatchJobExecutionRequest
    {
        ApplicationId = "some example string",
        ExecutionId = "some example string",
    });
    // TODO: Handle 'response' of type GetBatchJobExecutionResponse
}
catch (ApiException<GetBatchJobExecutionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetBatchJobExecutionAsResult(new GetBatchJobExecutionRequest
{
    ApplicationId = "some example string",
    ExecutionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetBatchJobExecutionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchJobExecutionRequest](src/AmazonMainframeModernization/Requests/Applications/GetBatchJobExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBatchJobExecutionResponse](src/AmazonMainframeModernization/Models/GetBatchJobExecutionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetBatchJobExecutionError](src/AmazonMainframeModernization/Errors/GetBatchJobExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetBatchJobExecutionResponse, GetBatchJobExecutionError&gt;&gt; GetBatchJobExecutionAsResult(GetBatchJobExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSetDetailsResponse&gt; GetDataSetDetails(GetDataSetDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of a specific data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetDataSetDetails(new GetDataSetDetailsRequest
    {
        ApplicationId = "some example string",
        DataSetName = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSetDetailsResponse
}
catch (ApiException<GetDataSetDetailsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetDataSetDetailsAsResult(new GetDataSetDetailsRequest
{
    ApplicationId = "some example string",
    DataSetName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataSetDetailsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSetDetailsRequest](src/AmazonMainframeModernization/Requests/Applications/GetDataSetDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSetDetailsResponse](src/AmazonMainframeModernization/Models/GetDataSetDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetDataSetDetailsError](src/AmazonMainframeModernization/Errors/GetDataSetDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataSetDetailsResponse, GetDataSetDetailsError&gt;&gt; GetDataSetDetailsAsResult(GetDataSetDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSetImportTaskResponse&gt; GetDataSetImportTask(GetDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of a data set import task initiated with the CreateDataSetImportTask operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetDataSetImportTask(new GetDataSetImportTaskRequest
    {
        ApplicationId = "some example string",
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSetImportTaskResponse
}
catch (ApiException<GetDataSetImportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetDataSetImportTaskAsResult(new GetDataSetImportTaskRequest
{
    ApplicationId = "some example string",
    TaskId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataSetImportTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSetImportTaskRequest](src/AmazonMainframeModernization/Requests/Applications/GetDataSetImportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSetImportTaskResponse](src/AmazonMainframeModernization/Models/GetDataSetImportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetDataSetImportTaskError](src/AmazonMainframeModernization/Errors/GetDataSetImportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataSetImportTaskResponse, GetDataSetImportTaskError&gt;&gt; GetDataSetImportTaskAsResult(GetDataSetImportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDeploymentResponse&gt; GetDeployment(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details of a specific deployment with a given deployment identifier.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.GetDeployment(new GetDeploymentRequest
    {
        DeploymentId = "some example string",
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type GetDeploymentResponse
}
catch (ApiException<GetDeploymentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.GetDeploymentAsResult(new GetDeploymentRequest
{
    DeploymentId = "some example string",
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDeploymentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeploymentRequest](src/AmazonMainframeModernization/Requests/Applications/GetDeploymentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDeploymentResponse](src/AmazonMainframeModernization/Models/GetDeploymentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetDeploymentError](src/AmazonMainframeModernization/Errors/GetDeploymentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDeploymentResponse, GetDeploymentError&gt;&gt; GetDeploymentAsResult(GetDeploymentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationVersionsResponse&gt; ListApplicationVersions(ListApplicationVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the application versions for a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListApplicationVersions(new ListApplicationVersionsRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListApplicationVersionsResponse
}
catch (ApiException<ListApplicationVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListApplicationVersionsAsResult(new ListApplicationVersionsRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListApplicationVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationVersionsRequest](src/AmazonMainframeModernization/Requests/Applications/ListApplicationVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationVersionsResponse](src/AmazonMainframeModernization/Models/ListApplicationVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListApplicationVersionsError](src/AmazonMainframeModernization/Errors/ListApplicationVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListApplicationVersionsResponse, ListApplicationVersionsError&gt;&gt; ListApplicationVersionsAsResult(ListApplicationVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListApplicationsResponse&gt; ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the applications associated with a specific Amazon Web Services account. You can provide the unique identifier of a specific runtime environment in a query parameter to see all applications associated with that environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListApplications(new ListApplicationsRequest());
    // TODO: Handle 'response' of type ListApplicationsResponse
}
catch (ApiException<ListApplicationsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListApplicationsAsResult(new ListApplicationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListApplicationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApplicationsRequest](src/AmazonMainframeModernization/Requests/Applications/ListApplicationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListApplicationsResponse](src/AmazonMainframeModernization/Models/ListApplicationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListApplicationsError](src/AmazonMainframeModernization/Errors/ListApplicationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListApplicationsResponse, ListApplicationsError&gt;&gt; ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBatchJobDefinitionsResponse&gt; ListBatchJobDefinitions(ListBatchJobDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the available batch job definitions based on the batch job resources uploaded during the application creation. You can use the batch job definitions in the list to start a batch job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListBatchJobDefinitions(new ListBatchJobDefinitionsRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListBatchJobDefinitionsResponse
}
catch (ApiException<ListBatchJobDefinitionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListBatchJobDefinitionsAsResult(new ListBatchJobDefinitionsRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBatchJobDefinitionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBatchJobDefinitionsRequest](src/AmazonMainframeModernization/Requests/Applications/ListBatchJobDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBatchJobDefinitionsResponse](src/AmazonMainframeModernization/Models/ListBatchJobDefinitionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListBatchJobDefinitionsError](src/AmazonMainframeModernization/Errors/ListBatchJobDefinitionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBatchJobDefinitionsResponse, ListBatchJobDefinitionsError&gt;&gt; ListBatchJobDefinitionsAsResult(ListBatchJobDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBatchJobExecutionsResponse&gt; ListBatchJobExecutions(ListBatchJobExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists historical, current, and scheduled batch job executions for a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListBatchJobExecutions(new ListBatchJobExecutionsRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListBatchJobExecutionsResponse
}
catch (ApiException<ListBatchJobExecutionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListBatchJobExecutionsAsResult(new ListBatchJobExecutionsRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBatchJobExecutionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBatchJobExecutionsRequest](src/AmazonMainframeModernization/Requests/Applications/ListBatchJobExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBatchJobExecutionsResponse](src/AmazonMainframeModernization/Models/ListBatchJobExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListBatchJobExecutionsError](src/AmazonMainframeModernization/Errors/ListBatchJobExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBatchJobExecutionsResponse, ListBatchJobExecutionsError&gt;&gt; ListBatchJobExecutionsAsResult(ListBatchJobExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSetImportHistoryResponse&gt; ListDataSetImportHistory(ListDataSetImportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data set imports for the specified application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListDataSetImportHistory(new ListDataSetImportHistoryRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSetImportHistoryResponse
}
catch (ApiException<ListDataSetImportHistoryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListDataSetImportHistoryAsResult(new ListDataSetImportHistoryRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataSetImportHistoryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSetImportHistoryRequest](src/AmazonMainframeModernization/Requests/Applications/ListDataSetImportHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSetImportHistoryResponse](src/AmazonMainframeModernization/Models/ListDataSetImportHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListDataSetImportHistoryError](src/AmazonMainframeModernization/Errors/ListDataSetImportHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataSetImportHistoryResponse, ListDataSetImportHistoryError&gt;&gt; ListDataSetImportHistoryAsResult(ListDataSetImportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSetsResponse&gt; ListDataSets(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data sets imported for a specific application. In Amazon Web Services Mainframe Modernization, data sets are associated with applications deployed on runtime environments. This is known as importing data sets. Currently, Amazon Web Services Mainframe Modernization can import data sets into catalogs using CreateDataSetImportTask.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListDataSets(new ListDataSetsRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSetsResponse
}
catch (ApiException<ListDataSetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListDataSetsAsResult(new ListDataSetsRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSetsRequest](src/AmazonMainframeModernization/Requests/Applications/ListDataSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSetsResponse](src/AmazonMainframeModernization/Models/ListDataSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListDataSetsError](src/AmazonMainframeModernization/Errors/ListDataSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataSetsResponse, ListDataSetsError&gt;&gt; ListDataSetsAsResult(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDeploymentsResponse&gt; ListDeployments(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all deployments of a specific application. A deployment is a combination of a specific application and a specific version of that application. Each deployment is mapped to a particular application version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.ListDeployments(new ListDeploymentsRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListDeploymentsResponse
}
catch (ApiException<ListDeploymentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.ListDeploymentsAsResult(new ListDeploymentsRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDeploymentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeploymentsRequest](src/AmazonMainframeModernization/Requests/Applications/ListDeploymentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDeploymentsResponse](src/AmazonMainframeModernization/Models/ListDeploymentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListDeploymentsError](src/AmazonMainframeModernization/Errors/ListDeploymentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDeploymentsResponse, ListDeploymentsError&gt;&gt; ListDeploymentsAsResult(ListDeploymentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartApplication(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts an application that is currently stopped.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.StartApplication(new StartApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.StartApplicationAsResult(new StartApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartApplicationRequest](src/AmazonMainframeModernization/Requests/Applications/StartApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[StartApplicationError](src/AmazonMainframeModernization/Errors/StartApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StartApplicationError&gt;&gt; StartApplicationAsResult(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartBatchJobResponse&gt; StartBatchJob(StartBatchJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a batch job and returns the unique identifier of this execution of the batch job. The associated application must be running in order to start the batch job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.StartBatchJob(new StartBatchJobRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type StartBatchJobResponse
}
catch (ApiException<StartBatchJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.StartBatchJobAsResult(new StartBatchJobRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartBatchJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartBatchJobRequest](src/AmazonMainframeModernization/Requests/Applications/StartBatchJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartBatchJobResponse](src/AmazonMainframeModernization/Models/StartBatchJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[StartBatchJobError](src/AmazonMainframeModernization/Errors/StartBatchJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartBatchJobResponse, StartBatchJobError&gt;&gt; StartBatchJobAsResult(StartBatchJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StopApplication(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a running application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.StopApplication(new StopApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StopApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.StopApplicationAsResult(new StopApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopApplicationRequest](src/AmazonMainframeModernization/Requests/Applications/StopApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[StopApplicationError](src/AmazonMainframeModernization/Errors/StopApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StopApplicationError&gt;&gt; StopApplicationAsResult(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateApplicationResponse&gt; UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an application and creates a new version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Applications.UpdateApplication(new UpdateApplicationRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateApplicationResponse
}
catch (ApiException<UpdateApplicationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Applications.UpdateApplicationAsResult(new UpdateApplicationRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateApplicationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApplicationRequest](src/AmazonMainframeModernization/Requests/Applications/UpdateApplicationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateApplicationResponse](src/AmazonMainframeModernization/Models/UpdateApplicationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[UpdateApplicationError](src/AmazonMainframeModernization/Errors/UpdateApplicationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateApplicationResponse, UpdateApplicationError&gt;&gt; UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EngineVersions

> Source: [EngineVersions](src/AmazonMainframeModernization/Api/EngineVersions.cs)

<details>
<summary><code>Task&lt;ListEngineVersionsResponse&gt; ListEngineVersions(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the available engine versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EngineVersions.ListEngineVersions(new ListEngineVersionsRequest());
    // TODO: Handle 'response' of type ListEngineVersionsResponse
}
catch (ApiException<ListEngineVersionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EngineVersions.ListEngineVersionsAsResult(new ListEngineVersionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEngineVersionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEngineVersionsRequest](src/AmazonMainframeModernization/Requests/EngineVersions/ListEngineVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEngineVersionsResponse](src/AmazonMainframeModernization/Models/ListEngineVersionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListEngineVersionsError](src/AmazonMainframeModernization/Errors/ListEngineVersionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEngineVersionsResponse, ListEngineVersionsError&gt;&gt; ListEngineVersionsAsResult(ListEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Environments

> Source: [Environments](src/AmazonMainframeModernization/Api/Environments.cs)

<details>
<summary><code>Task&lt;CreateEnvironmentResponse&gt; CreateEnvironment(CreateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a runtime environment for a given runtime engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.CreateEnvironment(new CreateEnvironmentRequest());
    // TODO: Handle 'response' of type CreateEnvironmentResponse
}
catch (ApiException<CreateEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.CreateEnvironmentAsResult(new CreateEnvironmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEnvironmentRequest](src/AmazonMainframeModernization/Requests/Environments/CreateEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEnvironmentResponse](src/AmazonMainframeModernization/Models/CreateEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[CreateEnvironmentError](src/AmazonMainframeModernization/Errors/CreateEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateEnvironmentResponse, CreateEnvironmentError&gt;&gt; CreateEnvironmentAsResult(CreateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteApplicationFromEnvironment2(DeleteApplicationFromEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific application from the specific runtime environment where it was previously deployed. You cannot delete a runtime environment using DeleteEnvironment if any application has ever been deployed to it. This API removes the association of the application with the runtime environment so you can delete the environment smoothly.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.DeleteApplicationFromEnvironment2(
        new DeleteApplicationFromEnvironment2Request
        {
            ApplicationId = "some example string",
            EnvironmentId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteApplicationFromEnvironment2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.DeleteApplicationFromEnvironment2AsResult(
    new DeleteApplicationFromEnvironment2Request
    {
        ApplicationId = "some example string",
        EnvironmentId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApplicationFromEnvironment2Request](src/AmazonMainframeModernization/Requests/Environments/DeleteApplicationFromEnvironment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[DeleteApplicationFromEnvironment2Error](src/AmazonMainframeModernization/Errors/DeleteApplicationFromEnvironment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteApplicationFromEnvironment2Error&gt;&gt; DeleteApplicationFromEnvironment2AsResult(DeleteApplicationFromEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteEnvironment(DeleteEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific runtime environment. The environment cannot contain deployed applications. If it does, you must delete those applications before you delete the environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.DeleteEnvironment(new DeleteEnvironmentRequest
    {
        EnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.DeleteEnvironmentAsResult(new DeleteEnvironmentRequest
{
    EnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEnvironmentRequest](src/AmazonMainframeModernization/Requests/Environments/DeleteEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[DeleteEnvironmentError](src/AmazonMainframeModernization/Errors/DeleteEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteEnvironmentError&gt;&gt; DeleteEnvironmentAsResult(DeleteEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEnvironmentResponse&gt; GetEnvironment(GetEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a specific runtime environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.GetEnvironment(new GetEnvironmentRequest
    {
        EnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetEnvironmentResponse
}
catch (ApiException<GetEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.GetEnvironmentAsResult(new GetEnvironmentRequest
{
    EnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEnvironmentRequest](src/AmazonMainframeModernization/Requests/Environments/GetEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEnvironmentResponse](src/AmazonMainframeModernization/Models/GetEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetEnvironmentError](src/AmazonMainframeModernization/Errors/GetEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEnvironmentResponse, GetEnvironmentError&gt;&gt; GetEnvironmentAsResult(GetEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEnvironmentsResponse&gt; ListEnvironments(ListEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the runtime environments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.ListEnvironments(new ListEnvironmentsRequest());
    // TODO: Handle 'response' of type ListEnvironmentsResponse
}
catch (ApiException<ListEnvironmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.ListEnvironmentsAsResult(new ListEnvironmentsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEnvironmentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEnvironmentsRequest](src/AmazonMainframeModernization/Requests/Environments/ListEnvironmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEnvironmentsResponse](src/AmazonMainframeModernization/Models/ListEnvironmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListEnvironmentsError](src/AmazonMainframeModernization/Errors/ListEnvironmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEnvironmentsResponse, ListEnvironmentsError&gt;&gt; ListEnvironmentsAsResult(ListEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEnvironmentResponse&gt; UpdateEnvironment(UpdateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration details for a specific runtime environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Environments.UpdateEnvironment(new UpdateEnvironmentRequest
    {
        EnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEnvironmentResponse
}
catch (ApiException<UpdateEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Environments.UpdateEnvironmentAsResult(new UpdateEnvironmentRequest
{
    EnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEnvironmentRequest](src/AmazonMainframeModernization/Requests/Environments/UpdateEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEnvironmentResponse](src/AmazonMainframeModernization/Models/UpdateEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[UpdateEnvironmentError](src/AmazonMainframeModernization/Errors/UpdateEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateEnvironmentResponse, UpdateEnvironmentError&gt;&gt; UpdateEnvironmentAsResult(UpdateEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonMainframeModernization/Api/Operations.cs)

<details>
<summary><code>Task&lt;CreateDataSetExportTaskResponse&gt; CreateDataSetExportTask(CreateDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a data set export task for a specific application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateDataSetExportTask(new CreateDataSetExportTaskRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type CreateDataSetExportTaskResponse
}
catch (ApiException<CreateDataSetExportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateDataSetExportTaskAsResult(new CreateDataSetExportTaskRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDataSetExportTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataSetExportTaskRequest](src/AmazonMainframeModernization/Requests/Operations/CreateDataSetExportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataSetExportTaskResponse](src/AmazonMainframeModernization/Models/CreateDataSetExportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[CreateDataSetExportTaskError](src/AmazonMainframeModernization/Errors/CreateDataSetExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDataSetExportTaskResponse, CreateDataSetExportTaskError&gt;&gt; CreateDataSetExportTaskAsResult(CreateDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSetExportTaskResponse&gt; GetDataSetExportTask(GetDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the status of a data set import task initiated with the CreateDataSetExportTask operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetDataSetExportTask(new GetDataSetExportTaskRequest
    {
        ApplicationId = "some example string",
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type GetDataSetExportTaskResponse
}
catch (ApiException<GetDataSetExportTaskError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetDataSetExportTaskAsResult(new GetDataSetExportTaskRequest
{
    ApplicationId = "some example string",
    TaskId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataSetExportTaskResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSetExportTaskRequest](src/AmazonMainframeModernization/Requests/Operations/GetDataSetExportTaskRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSetExportTaskResponse](src/AmazonMainframeModernization/Models/GetDataSetExportTaskResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetDataSetExportTaskError](src/AmazonMainframeModernization/Errors/GetDataSetExportTaskError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataSetExportTaskResponse, GetDataSetExportTaskError&gt;&gt; GetDataSetExportTaskAsResult(GetDataSetExportTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListBatchJobRestartPointsResponse&gt; ListBatchJobRestartPoints(ListBatchJobRestartPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the job steps for a JCL file to restart a batch job. This is only applicable for Micro Focus engine with versions 8.0.6 and above.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListBatchJobRestartPoints(new ListBatchJobRestartPointsRequest
    {
        ApplicationId = "some example string",
        ExecutionId = "some example string",
    });
    // TODO: Handle 'response' of type ListBatchJobRestartPointsResponse
}
catch (ApiException<ListBatchJobRestartPointsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListBatchJobRestartPointsAsResult(new ListBatchJobRestartPointsRequest
{
    ApplicationId = "some example string",
    ExecutionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListBatchJobRestartPointsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListBatchJobRestartPointsRequest](src/AmazonMainframeModernization/Requests/Operations/ListBatchJobRestartPointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListBatchJobRestartPointsResponse](src/AmazonMainframeModernization/Models/ListBatchJobRestartPointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListBatchJobRestartPointsError](src/AmazonMainframeModernization/Errors/ListBatchJobRestartPointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListBatchJobRestartPointsResponse, ListBatchJobRestartPointsError&gt;&gt; ListBatchJobRestartPointsAsResult(ListBatchJobRestartPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSetExportHistoryResponse&gt; ListDataSetExportHistory(ListDataSetExportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the data set exports for the specified application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListDataSetExportHistory(new ListDataSetExportHistoryRequest
    {
        ApplicationId = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSetExportHistoryResponse
}
catch (ApiException<ListDataSetExportHistoryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListDataSetExportHistoryAsResult(new ListDataSetExportHistoryRequest
{
    ApplicationId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataSetExportHistoryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSetExportHistoryRequest](src/AmazonMainframeModernization/Requests/Operations/ListDataSetExportHistoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSetExportHistoryResponse](src/AmazonMainframeModernization/Models/ListDataSetExportHistoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListDataSetExportHistoryError](src/AmazonMainframeModernization/Errors/ListDataSetExportHistoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataSetExportHistoryResponse, ListDataSetExportHistoryError&gt;&gt; ListDataSetExportHistoryAsResult(ListDataSetExportHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SignedBiUrl

> Source: [SignedBiUrl](src/AmazonMainframeModernization/Api/SignedBiUrl.cs)

<details>
<summary><code>Task&lt;GetSignedBluinsightsUrlResponse&gt; GetSignedBluinsightsUrl(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a single sign-on URL that can be used to connect to AWS Blu Insights.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SignedBiUrl.GetSignedBluinsightsUrl();
    // TODO: Handle 'response' of type GetSignedBluinsightsUrlResponse
}
catch (ApiException<GetSignedBluinsightsUrlError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SignedBiUrl.GetSignedBluinsightsUrlAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSignedBluinsightsUrlResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSignedBluinsightsUrlResponse](src/AmazonMainframeModernization/Models/GetSignedBluinsightsUrlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[GetSignedBluinsightsUrlError](src/AmazonMainframeModernization/Errors/GetSignedBluinsightsUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSignedBluinsightsUrlResponse, GetSignedBluinsightsUrlError&gt;&gt; GetSignedBluinsightsUrlAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonMainframeModernization/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonMainframeModernization/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonMainframeModernization/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonMainframeModernization/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonMainframeModernization/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonMainframeModernization/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonMainframeModernization/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonMainframeModernization/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonMainframeModernization/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

