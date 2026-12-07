using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the EnableHealthServiceAccessForOrganization operation.
/// </summary>
public sealed record EnableHealthServiceAccessForOrganizationRequest
{
    public required XAmzTargetEnableHealthServiceAccessForOrganization XAmzTarget { get; init; }
}
