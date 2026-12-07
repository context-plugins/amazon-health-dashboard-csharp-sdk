using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsHealthApIsAndNotificationsOperationsApi>))]
public sealed class XAmzTargetAwsHealthApIsAndNotificationsOperationsApi : OpenStringEnum<XAmzTargetAwsHealthApIsAndNotificationsOperationsApi>
{
    private XAmzTargetAwsHealthApIsAndNotificationsOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsHealthApIsAndNotificationsOperationsApi AwsHealth20160804DescribeEntityAggregatesForOrganization = new(
        "AWSHealth_20160804.DescribeEntityAggregatesForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEntityAggregatesForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DescribeEntityAggregatesForOrganization => onAwsHealth20160804DescribeEntityAggregatesForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEntityAggregatesForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804DescribeEntityAggregatesForOrganization) onAwsHealth20160804DescribeEntityAggregatesForOrganization();
        else otherwise(Value);
    }
}
