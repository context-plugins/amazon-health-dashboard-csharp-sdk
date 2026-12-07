using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

/// <summary>
/// The actionability classification of the event. Possible values are ACTION_REQUIRED, ACTION_MAY_BE_REQUIRED and INFORMATIONAL. Events with ACTION_REQUIRED actionability require customer action to resolve or mitigate the event. Events with ACTION_MAY_BE_REQUIRED actionability indicates that the current status is unknown or conditional and inspection is needed to determine if action is required. Events with INFORMATIONAL actionability are provided for awareness and do not require immediate action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionabilityVariantSfrskf>))]
public sealed class ActionabilityVariantSfrskf : OpenStringEnum<ActionabilityVariantSfrskf>
{
    private ActionabilityVariantSfrskf(string value) : base(value)
    {
    }

    public static readonly ActionabilityVariantSfrskf ActionRequired = new("ACTION_REQUIRED");

    public static readonly ActionabilityVariantSfrskf ActionMayBeRequired = new("ACTION_MAY_BE_REQUIRED");

    public static readonly ActionabilityVariantSfrskf Informational = new("INFORMATIONAL");

    public TResult Match<TResult>(Func<TResult> onActionRequired,
        Func<TResult> onActionMayBeRequired,
        Func<TResult> onInformational,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ActionRequired => onActionRequired(),
            _ when this == ActionMayBeRequired => onActionMayBeRequired(),
            _ when this == Informational => onInformational(),
            _ => otherwise(Value)
        };

    public void Match(Action onActionRequired,
        Action onActionMayBeRequired,
        Action onInformational,
        Action<string> otherwise)
    {
        if (this == ActionRequired) onActionRequired();
        else if (this == ActionMayBeRequired) onActionMayBeRequired();
        else if (this == Informational) onInformational();
        else otherwise(Value);
    }
}
