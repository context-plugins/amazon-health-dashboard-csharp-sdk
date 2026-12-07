using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventAggregates>))]
public sealed class XAmzTargetDescribeEventAggregates : OpenStringEnum<XAmzTargetDescribeEventAggregates>
{
    private XAmzTargetDescribeEventAggregates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventAggregates AwsHealth20160804DescribeEventAggregates = new(
        "AWSHealth_20160804.DescribeEventAggregates");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEventAggregates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeEventAggregates => onAwsHealth20160804DescribeEventAggregates(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEventAggregates, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeEventAggregates) onAwsHealth20160804DescribeEventAggregates();
        else otherwise(Value);
    }
}
