using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventsForOrganization>))]
public sealed class XAmzTargetDescribeEventsForOrganization : OpenStringEnum<XAmzTargetDescribeEventsForOrganization>
{
    private XAmzTargetDescribeEventsForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventsForOrganization AwsHealth20160804DescribeEventsForOrganization = new(
        "AWSHealth_20160804.DescribeEventsForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEventsForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DescribeEventsForOrganization => onAwsHealth20160804DescribeEventsForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEventsForOrganization, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeEventsForOrganization) onAwsHealth20160804DescribeEventsForOrganization();
        else otherwise(Value);
    }
}
