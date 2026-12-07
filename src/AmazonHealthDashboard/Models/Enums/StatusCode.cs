using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

/// <summary>
/// The most recent status of the entity affected by the event. The possible values are IMPAIRED, UNIMPAIRED, UNKNOWN, PENDING, and RESOLVED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode Impaired = new("IMPAIRED");

    public static readonly StatusCode Unimpaired = new("UNIMPAIRED");

    public static readonly StatusCode Unknown = new("UNKNOWN");

    public static readonly StatusCode Pending = new("PENDING");

    public static readonly StatusCode Resolved = new("RESOLVED");

    public TResult Match<TResult>(Func<TResult> onImpaired,
        Func<TResult> onUnimpaired,
        Func<TResult> onUnknown,
        Func<TResult> onPending,
        Func<TResult> onResolved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Impaired => onImpaired(),
            _ when this == Unimpaired => onUnimpaired(),
            _ when this == Unknown => onUnknown(),
            _ when this == Pending => onPending(),
            _ when this == Resolved => onResolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onImpaired,
        Action onUnimpaired,
        Action onUnknown,
        Action onPending,
        Action onResolved,
        Action<string> otherwise)
    {
        if (this == Impaired) onImpaired();
        else if (this == Unimpaired) onUnimpaired();
        else if (this == Unknown) onUnknown();
        else if (this == Pending) onPending();
        else if (this == Resolved) onResolved();
        else otherwise(Value);
    }
}
