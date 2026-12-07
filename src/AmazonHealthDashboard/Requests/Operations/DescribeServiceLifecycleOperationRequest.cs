using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.Operations;

/// <summary>
/// The inputs of the DescribeServiceLifecycle operation.
/// </summary>
public sealed record DescribeServiceLifecycleOperationRequest
{
    public required XAmzTargetDescribeServiceLifecycle XAmzTarget { get; init; }
}
