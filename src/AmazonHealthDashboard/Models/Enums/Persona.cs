using System;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Enum;

namespace AmazonHealthDashboard.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Persona>))]
public sealed class Persona : OpenStringEnum<Persona>
{
    private Persona(string value) : base(value)
    {
    }

    public static readonly Persona Operations = new("OPERATIONS");

    public static readonly Persona Security = new("SECURITY");

    public static readonly Persona Billing = new("BILLING");

    public TResult Match<TResult>(Func<TResult> onOperations,
        Func<TResult> onSecurity,
        Func<TResult> onBilling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Operations => onOperations(),
            _ when this == Security => onSecurity(),
            _ when this == Billing => onBilling(),
            _ => otherwise(Value)
        };

    public void Match(Action onOperations, Action onSecurity, Action onBilling, Action<string> otherwise)
    {
        if (this == Operations) onOperations();
        else if (this == Security) onSecurity();
        else if (this == Billing) onBilling();
        else otherwise(Value);
    }
}
