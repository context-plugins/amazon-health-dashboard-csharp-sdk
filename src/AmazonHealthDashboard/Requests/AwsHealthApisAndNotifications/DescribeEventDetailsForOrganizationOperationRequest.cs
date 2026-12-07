using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeEventDetailsForOrganization operation.
/// </summary>
public sealed record DescribeEventDetailsForOrganizationOperationRequest
{
    public required XAmzTargetDescribeEventDetailsForOrganization XAmzTarget { get; init; }
}
