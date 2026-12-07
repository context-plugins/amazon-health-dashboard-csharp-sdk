using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeEventDetails operation.
/// </summary>
public sealed record DescribeEventDetailsOperationRequest
{
    public required XAmzTargetDescribeEventDetails XAmzTarget { get; init; }
}
