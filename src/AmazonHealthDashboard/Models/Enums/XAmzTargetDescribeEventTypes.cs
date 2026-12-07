using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventTypes>))]
public sealed class XAmzTargetDescribeEventTypes : OpenStringEnum<XAmzTargetDescribeEventTypes>
{
    private XAmzTargetDescribeEventTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventTypes AwsHealth20160804DescribeEventTypes = new(
        "AWSHealth_20160804.DescribeEventTypes");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEventTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeEventTypes => onAwsHealth20160804DescribeEventTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEventTypes, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeEventTypes) onAwsHealth20160804DescribeEventTypes();
        else otherwise(Value);
    }
}
