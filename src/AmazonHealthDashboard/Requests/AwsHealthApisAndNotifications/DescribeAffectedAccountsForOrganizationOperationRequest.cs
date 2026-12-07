using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Requests.AwsHealthApisAndNotifications;

/// <summary>
/// The inputs of the DescribeAffectedAccountsForOrganization operation.
/// </summary>
public sealed record DescribeAffectedAccountsForOrganizationOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
