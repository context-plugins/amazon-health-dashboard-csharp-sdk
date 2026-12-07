using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeEventTypes operation.
/// </summary>
public sealed record DescribeEventTypesOperationRequest
{
    public required XAmzTargetDescribeEventTypes XAmzTarget { get; init; }
}
