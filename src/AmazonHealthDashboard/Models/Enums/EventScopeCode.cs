using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

/// <summary>
/// This parameter specifies if the Health event is a public Amazon Web Services service event or an account-specific event. If the eventScopeCode value is PUBLIC, then the affectedAccounts value is always empty. If the eventScopeCode value is ACCOUNT_SPECIFIC, then the affectedAccounts value lists the affected Amazon Web Services accounts in your organization. For example, if an event affects a service such as Amazon Elastic Compute Cloud and you have Amazon Web Services accounts that use that service, those account IDs appear in the response. If the eventScopeCode value is NONE, then the eventAr
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventScopeCode>))]
public sealed class EventScopeCode : OpenStringEnum<EventScopeCode>
{
    private EventScopeCode(string value) : base(value)
    {
    }

    public static readonly EventScopeCode Public = new("PUBLIC");

    public static readonly EventScopeCode AccountSpecific = new("ACCOUNT_SPECIFIC");

    public static readonly EventScopeCode None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onAccountSpecific,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == AccountSpecific => onAccountSpecific(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onAccountSpecific, Action onNone, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == AccountSpecific) onAccountSpecific();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
