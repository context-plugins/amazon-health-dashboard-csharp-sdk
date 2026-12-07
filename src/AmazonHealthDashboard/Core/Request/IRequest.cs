using System.Net.Http;

namespace AmazonHealthDashboard.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
