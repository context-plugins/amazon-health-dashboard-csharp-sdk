using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEvents>))]
public sealed class XAmzTargetDescribeEvents : OpenStringEnum<XAmzTargetDescribeEvents>
{
    private XAmzTargetDescribeEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEvents AwsHealth20160804DescribeEvents = new(
        "AWSHealth_20160804.DescribeEvents");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeEvents => onAwsHealth20160804DescribeEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEvents, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeEvents) onAwsHealth20160804DescribeEvents();
        else otherwise(Value);
    }
}
