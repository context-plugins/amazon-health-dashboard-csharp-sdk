using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeServiceLifecycle>))]
public sealed class XAmzTargetDescribeServiceLifecycle : OpenStringEnum<XAmzTargetDescribeServiceLifecycle>
{
    private XAmzTargetDescribeServiceLifecycle(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeServiceLifecycle AwsHealth20160804DescribeServiceLifecycle = new(
        "AWSHealth_20160804.DescribeServiceLifecycle");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeServiceLifecycle,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeServiceLifecycle => onAwsHealth20160804DescribeServiceLifecycle(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeServiceLifecycle, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeServiceLifecycle) onAwsHealth20160804DescribeServiceLifecycle();
        else otherwise(Value);
    }
}
