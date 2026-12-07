using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AwsHealth20160804DescribeAffectedAccountsForOrganization = new(
        "AWSHealth_20160804.DescribeAffectedAccountsForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeAffectedAccountsForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DescribeAffectedAccountsForOrganization => onAwsHealth20160804DescribeAffectedAccountsForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeAffectedAccountsForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804DescribeAffectedAccountsForOrganization) onAwsHealth20160804DescribeAffectedAccountsForOrganization();
        else otherwise(Value);
    }
}
