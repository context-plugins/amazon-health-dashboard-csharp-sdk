using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventStatusCode>))]
public sealed class EventStatusCode : OpenStringEnum<EventStatusCode>
{
    private EventStatusCode(string value) : base(value)
    {
    }

    public static readonly EventStatusCode Open = new("open");

    public static readonly EventStatusCode Closed = new("closed");

    public static readonly EventStatusCode Upcoming = new("upcoming");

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
