using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventTypeCategory>))]
public sealed class EventTypeCategory : OpenStringEnum<EventTypeCategory>
{
    private EventTypeCategory(string value) : base(value)
    {
    }

    public static readonly EventTypeCategory Issue = new("issue");

    public static readonly EventTypeCategory AccountNotification = new("accountNotification");

    public static readonly EventTypeCategory ScheduledChange = new("scheduledChange");

    public static readonly EventTypeCategory Investigation = new("investigation");

    public TResult Match<TResult>(Func<TResult> onIssue,
        Func<TResult> onAccountNotification,
        Func<TResult> onScheduledChange,
        Func<TResult> onInvestigation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Issue => onIssue(),
            _ when this == AccountNotification => onAccountNotification(),
            _ when this == ScheduledChange => onScheduledChange(),
            _ when this == Investigation => onInvestigation(),
            _ => otherwise(Value)
        };

    public void Match(Action onIssue,
        Action onAccountNotification,
        Action onScheduledChange,
        Action onInvestigation,
        Action<string> otherwise)
    {
        if (this == Issue) onIssue();
        else if (this == AccountNotification) onAccountNotification();
        else if (this == ScheduledChange) onScheduledChange();
        else if (this == Investigation) onInvestigation();
        else otherwise(Value);
    }
}
