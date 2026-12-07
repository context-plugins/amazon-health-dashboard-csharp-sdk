using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

/// <summary>
/// A list of event type category codes. Possible values are issue, accountNotification, or scheduledChange. Currently, the investigation value isn't supported at this time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventTypeCategoryVariantEipahs>))]
public sealed class EventTypeCategoryVariantEipahs : OpenStringEnum<EventTypeCategoryVariantEipahs>
{
    private EventTypeCategoryVariantEipahs(string value) : base(value)
    {
    }

    public static readonly EventTypeCategoryVariantEipahs Issue = new("issue");

    public static readonly EventTypeCategoryVariantEipahs AccountNotification = new("accountNotification");

    public static readonly EventTypeCategoryVariantEipahs ScheduledChange = new("scheduledChange");

    public static readonly EventTypeCategoryVariantEipahs Investigation = new("investigation");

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
