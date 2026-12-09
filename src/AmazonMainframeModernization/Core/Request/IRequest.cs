using System.Net.Http;

namespace AmazonMainframeModernization.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
