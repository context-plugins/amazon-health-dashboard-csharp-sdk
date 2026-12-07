using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DisableHealthServiceAccessForOrganization operation.
/// </summary>
public sealed record DisableHealthServiceAccessForOrganizationRequest
{
    public required XAmzTargetDisableHealthServiceAccessForOrganization XAmzTarget { get; init; }
}
