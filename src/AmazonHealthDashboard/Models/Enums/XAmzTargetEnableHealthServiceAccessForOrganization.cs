using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableHealthServiceAccessForOrganization>))]
public sealed class XAmzTargetEnableHealthServiceAccessForOrganization : OpenStringEnum<XAmzTargetEnableHealthServiceAccessForOrganization>
{
    private XAmzTargetEnableHealthServiceAccessForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableHealthServiceAccessForOrganization AwsHealth20160804EnableHealthServiceAccessForOrganization = new(
        "AWSHealth_20160804.EnableHealthServiceAccessForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804EnableHealthServiceAccessForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804EnableHealthServiceAccessForOrganization => onAwsHealth20160804EnableHealthServiceAccessForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804EnableHealthServiceAccessForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804EnableHealthServiceAccessForOrganization) onAwsHealth20160804EnableHealthServiceAccessForOrganization();
        else otherwise(Value);
    }
}
