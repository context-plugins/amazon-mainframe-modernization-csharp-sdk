using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonMainframeModernization.Core;
using AmazonMainframeModernization.Core.Exceptions;
using AmazonMainframeModernization.Core.Request;
using AmazonMainframeModernization.Core.Response;
using AmazonMainframeModernization.Errors;
using AmazonMainframeModernization.Models;

namespace AmazonMainframeModernization.Api;

public sealed class SignedBiUrl
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SignedBiUrl(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Signed Bluinsights Url
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSignedBluinsightsUrlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSignedBluinsightsUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a single sign-on URL that can be used to connect to AWS Blu Insights.
    /// </remarks>
    public Task<GetSignedBluinsightsUrlResponse> GetSignedBluinsightsUrl(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/signed-bi-url"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSignedBluinsightsUrlResponse>(),
            GetSignedBluinsightsUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
