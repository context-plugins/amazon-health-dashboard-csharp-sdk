using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeHealthServiceStatusForOrganization>))]
public sealed class XAmzTargetDescribeHealthServiceStatusForOrganization : OpenStringEnum<XAmzTargetDescribeHealthServiceStatusForOrganization>
{
    private XAmzTargetDescribeHealthServiceStatusForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeHealthServiceStatusForOrganization AwsHealth20160804DescribeHealthServiceStatusForOrganization = new(
        "AWSHealth_20160804.DescribeHealthServiceStatusForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeHealthServiceStatusForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DescribeHealthServiceStatusForOrganization => onAwsHealth20160804DescribeHealthServiceStatusForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeHealthServiceStatusForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804DescribeHealthServiceStatusForOrganization) onAwsHealth20160804DescribeHealthServiceStatusForOrganization();
        else otherwise(Value);
    }
}
