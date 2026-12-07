using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeEventsForOrganization operation.
/// </summary>
public sealed record DescribeEventsForOrganizationOperationRequest
{
    public required XAmzTargetDescribeEventsForOrganization XAmzTarget { get; init; }
}
