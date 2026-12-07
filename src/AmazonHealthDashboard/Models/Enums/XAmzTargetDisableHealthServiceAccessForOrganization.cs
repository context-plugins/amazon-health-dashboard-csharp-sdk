using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableHealthServiceAccessForOrganization>))]
public sealed class XAmzTargetDisableHealthServiceAccessForOrganization : OpenStringEnum<XAmzTargetDisableHealthServiceAccessForOrganization>
{
    private XAmzTargetDisableHealthServiceAccessForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableHealthServiceAccessForOrganization AwsHealth20160804DisableHealthServiceAccessForOrganization = new(
        "AWSHealth_20160804.DisableHealthServiceAccessForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsHealth20160804DisableHealthServiceAccessForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsHealth20160804DisableHealthServiceAccessForOrganization => onAwsHealth20160804DisableHealthServiceAccessForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsHealth20160804DisableHealthServiceAccessForOrganization, Action<string> otherwise)
    {
        if (this ==
            AwsHealth20160804DisableHealthServiceAccessForOrganization) onAwsHealth20160804DisableHealthServiceAccessForOrganization();
        else otherwise(Value);
    }
}
