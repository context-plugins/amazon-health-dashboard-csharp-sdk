using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventDetailsForOrganization>))]
public sealed class XAmzTargetDescribeEventDetailsForOrganization : OpenStringEnum<XAmzTargetDescribeEventDetailsForOrganization>
{
    private XAmzTargetDescribeEventDetailsForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventDetailsForOrganization AwsHealth20160804DescribeEventDetailsForOrganization = new(
        "AWSHealth_20160804.DescribeEventDetailsForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEventDetailsForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DescribeEventDetailsForOrganization => onAwsHealth20160804DescribeEventDetailsForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEventDetailsForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804DescribeEventDetailsForOrganization) onAwsHealth20160804DescribeEventDetailsForOrganization();
        else otherwise(Value);
    }
}
