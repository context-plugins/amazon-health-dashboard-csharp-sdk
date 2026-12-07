using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeEventAggregates operation.
/// </summary>
public sealed record DescribeEventAggregatesOperationRequest
{
    public required XAmzTargetDescribeEventAggregates XAmzTarget { get; init; }
}
