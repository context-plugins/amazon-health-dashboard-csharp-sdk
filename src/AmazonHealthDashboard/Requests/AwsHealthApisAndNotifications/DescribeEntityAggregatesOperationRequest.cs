using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeEntityAggregates operation.
/// </summary>
public sealed record DescribeEntityAggregatesOperationRequest
{
    public required XAmzTargetDescribeEntityAggregates XAmzTarget { get; init; }
}
