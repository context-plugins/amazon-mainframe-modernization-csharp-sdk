using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMainframeModernization.Core.ErrorResponse;
using AmazonMainframeModernization.Core.Models;
using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Errors;

public sealed class GetDataSetDetailsError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ExecutionTimeoutException> _executionTimeoutExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private GetDataSetDetailsError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<ExecutionTimeoutException> executionTimeoutExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _executionTimeoutExceptionValue = executionTimeoutExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static GetDataSetDetailsError AsAccessDeniedException(AccessDeniedException value) =>
        new(
            Optional<AccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetDataSetDetailsError AsConflictException(ConflictException value) =>
        new(
            default,
            Optional<ConflictException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetDataSetDetailsError AsExecutionTimeoutException(ExecutionTimeoutException value) =>
        new(
            default,
            default,
            Optional<ExecutionTimeoutException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static GetDataSetDetailsError AsInternalServerException(InternalServerException value) =>
        new(
            default,
            default,
            default,
            Optional<InternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static GetDataSetDetailsError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static GetDataSetDetailsError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default,
            default);

    private static GetDataSetDetailsError AsThrottlingException(ThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ThrottlingException>.Some(value),
            default,
            default);

    private static GetDataSetDetailsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ValidationExceptionModel>.Some(value),
            default);

    private static GetDataSetDetailsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetExecutionTimeoutException([NotNullWhen(true)] out ExecutionTimeoutException? value) =>
        _executionTimeoutExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ConflictException, TResult> onConflictException,
        Func<ExecutionTimeoutException, TResult> onExecutionTimeoutException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetExecutionTimeoutException(
                out var executionTimeoutExceptionValue) => onExecutionTimeoutException(executionTimeoutExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetDataSetDetailsError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ConflictException> onConflictException,
        Action<ExecutionTimeoutException> onExecutionTimeoutException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<ThrottlingException> onThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetExecutionTimeoutException(out var executionTimeoutExceptionValue)) onExecutionTimeoutException(
            executionTimeoutExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetDataSetDetailsError)} holds no value.");
    }

    private static Task<GetDataSetDetailsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            504 => response.Json<ExecutionTimeoutException>().As(AsExecutionTimeoutException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetDataSetDetailsError> Response { get; } = new(Create);
}
