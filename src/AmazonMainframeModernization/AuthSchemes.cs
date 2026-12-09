using AmazonMainframeModernization.Core;
using AmazonMainframeModernization.Core.Authentication;
using AmazonMainframeModernization.Core.Authentication.ApiKey;

namespace AmazonMainframeModernization;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonMainframeModernizationClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_MAINFRAME_MODERNIZATION_SIGV4"));
    }
}
