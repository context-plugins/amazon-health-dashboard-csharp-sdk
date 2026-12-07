using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeAffectedEntitiesForOrganization operation.
/// </summary>
public sealed record DescribeAffectedEntitiesForOrganizationOperationRequest
{
    public required XAmzTargetDescribeAffectedEntitiesForOrganization XAmzTarget { get; init; }
}
