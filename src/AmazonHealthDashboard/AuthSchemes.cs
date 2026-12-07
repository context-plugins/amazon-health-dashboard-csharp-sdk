using AmazonHealthDashboard.Core;
using AmazonHealthDashboard.Core.Authentication;
using AmazonHealthDashboard.Core.Authentication.ApiKey;

namespace AmazonHealthDashboard;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonHealthDashboardClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_HEALTH_DASHBOARD_SIGV4"));
    }
}
