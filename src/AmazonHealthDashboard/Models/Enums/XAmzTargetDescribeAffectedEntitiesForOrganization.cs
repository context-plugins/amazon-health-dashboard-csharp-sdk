using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAffectedEntitiesForOrganization>))]
public sealed class XAmzTargetDescribeAffectedEntitiesForOrganization : OpenStringEnum<XAmzTargetDescribeAffectedEntitiesForOrganization>
{
    private XAmzTargetDescribeAffectedEntitiesForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAffectedEntitiesForOrganization AwsHealth20160804DescribeAffectedEntitiesForOrganization = new(
        "AWSHealth_20160804.DescribeAffectedEntitiesForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeAffectedEntitiesForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DescribeAffectedEntitiesForOrganization => onAwsHealth20160804DescribeAffectedEntitiesForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeAffectedEntitiesForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804DescribeAffectedEntitiesForOrganization) onAwsHealth20160804DescribeAffectedEntitiesForOrganization();
        else otherwise(Value);
    }
}
