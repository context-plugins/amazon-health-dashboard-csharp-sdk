using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAffectedEntities>))]
public sealed class XAmzTargetDescribeAffectedEntities : OpenStringEnum<XAmzTargetDescribeAffectedEntities>
{
    private XAmzTargetDescribeAffectedEntities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAffectedEntities AwsHealth20160804DescribeAffectedEntities = new(
        "AWSHealth_20160804.DescribeAffectedEntities");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DescribeAffectedEntities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsHealth20160804DescribeAffectedEntities => onAwsHealth20160804DescribeAffectedEntities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DescribeAffectedEntities, Action<string> otherwise)
    {
        if (this == AwsHealth20160804DescribeAffectedEntities) onAwsHealth20160804DescribeAffectedEntities();
        else otherwise(Value);
    }
}
