using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeEventDetails>))]
public sealed class XAmzTargetDescribeEventDetails : OpenStringEnum<XAmzTargetDescribeEventDetails>
{
    private XAmzTargetDescribeEventDetails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeEventDetails AwsHealth20160804DescribeEventDetails = new(
        "AWSHealth_20160804.DescribeEventDetails");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeEventDetails,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeEventDetails => onAwsHealth20160804DescribeEventDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeEventDetails, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeEventDetails) onAwsHealth20160804DescribeEventDetails();
        else otherwise(Value);
    }
}
