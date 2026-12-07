using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

/// <summary>
/// A list of event type category codes. Possible values are issue, accountNotification, or scheduledChange. Currently, the investigation value isn't supported at this time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Category>))]
public sealed class Category : OpenStringEnum<Category>
{
    private Category(string value) : base(value)
    {
    }

    public static readonly Category Issue = new("issue");

    public static readonly Category AccountNotification = new("accountNotification");

    public static readonly Category ScheduledChange = new("scheduledChange");

    public static readonly Category Investigation = new("investigation");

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
