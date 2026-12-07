using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEntityAggregatesForOrganization operation.
/// </summary>
public sealed record DescribeEntityAggregatesForOrganizationOperationRequest
{
    public required XAmzTargetAwsHealthApIsAndNotificationsOperationsApi XAmzTarget { get; init; }
}
