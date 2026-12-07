using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeAffectedEntities operation.
/// </summary>
public sealed record DescribeAffectedEntitiesOperationRequest
{
    public required XAmzTargetDescribeAffectedEntities XAmzTarget { get; init; }
}
