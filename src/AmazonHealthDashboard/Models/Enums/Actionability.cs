using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Actionability>))]
public sealed class Actionability : OpenStringEnum<Actionability>
{
    private Actionability(string value) : base(value)
    {
    }

    public static readonly Actionability ActionRequired = new("ACTION_REQUIRED");

    public static readonly Actionability ActionMayBeRequired = new("ACTION_MAY_BE_REQUIRED");

    public static readonly Actionability Informational = new("INFORMATIONAL");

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
