using System.Net.Http;
using AmazonMainframeModernization.Api;
using AmazonMainframeModernization.Core;
using AmazonMainframeModernization.Core.Configuration;
using AmazonMainframeModernization.Core.Logging;
using AmazonMainframeModernization.Core.Models;

namespace AmazonMainframeModernization;

/// <summary>
/// Generated from AWS's published Smithy model for AWSMainframeModernization. 23 operation(s).
/// </summary>
public sealed class AmazonMainframeModernizationClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonMainframeModernizationClient(HttpClient httpClient, AmazonMainframeModernizationClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonMainframeModernizationClient/2021-04-28 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2021-04-28"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_MAINFRAME_MODERNIZATION_LOG"),
            "AmazonMainframeModernizationClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public EngineVersions EngineVersions => field ??= new EngineVersions(_rawClient, _server, _auth);

    public Environments Environments => field ??= new Environments(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public SignedBiUrl SignedBiUrl => field ??= new SignedBiUrl(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
