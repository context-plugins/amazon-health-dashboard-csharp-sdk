using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeHealthServiceStatusForOrganization operation.
/// </summary>
public sealed record DescribeHealthServiceStatusForOrganizationRequest
{
    public required XAmzTargetDescribeHealthServiceStatusForOrganization XAmzTarget { get; init; }
}
