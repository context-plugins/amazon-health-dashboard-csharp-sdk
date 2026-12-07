using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

/// <summary>
/// The most recent status of the event. Possible values are open, closed, and upcoming.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeOpen>))]
public sealed class StatusCodeOpen : OpenStringEnum<StatusCodeOpen>
{
    private StatusCodeOpen(string value) : base(value)
    {
    }

    public static readonly StatusCodeOpen Open = new("open");

    public static readonly StatusCodeOpen Closed = new("closed");

    public static readonly StatusCodeOpen Upcoming = new("upcoming");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onClosed,
        Func<TResult> onUpcoming,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ when this == Upcoming => onUpcoming(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action onUpcoming, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else if (this == Upcoming) onUpcoming();
        else otherwise(Value);
    }
}
