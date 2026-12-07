using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusCodeVariantJdpaso>))]
public sealed class StatusCodeVariantJdpaso : OpenStringEnum<StatusCodeVariantJdpaso>
{
    private StatusCodeVariantJdpaso(string value) : base(value)
    {
    }

    public static readonly StatusCodeVariantJdpaso Impaired = new("IMPAIRED");

    public static readonly StatusCodeVariantJdpaso Unimpaired = new("UNIMPAIRED");

    public static readonly StatusCodeVariantJdpaso Unknown = new("UNKNOWN");

    public static readonly StatusCodeVariantJdpaso Pending = new("PENDING");

    public static readonly StatusCodeVariantJdpaso Resolved = new("RESOLVED");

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
