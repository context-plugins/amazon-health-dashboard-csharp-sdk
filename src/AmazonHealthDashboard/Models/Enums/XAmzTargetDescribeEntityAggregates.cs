using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEntityAggregates>))]
public sealed class XAmzTargetDescribeEntityAggregates : OpenStringEnum<XAmzTargetDescribeEntityAggregates>
{
    private XAmzTargetDescribeEntityAggregates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEntityAggregates AwsHealth20160804DescribeEntityAggregates = new(
        "AWSHealth_20160804.DescribeEntityAggregates");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEntityAggregates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeEntityAggregates => onAwsHealth20160804DescribeEntityAggregates(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEntityAggregates, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeEntityAggregates) onAwsHealth20160804DescribeEntityAggregates();
        else otherwise(Value);
    }
}
