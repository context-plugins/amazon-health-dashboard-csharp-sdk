using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Models;

public record EventTypeFilter
{
    /// <summary>
    /// A list of event type codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeCodes")]
    public IReadOnlyList<string>? EventTypeCodes { get; init; }

    /// <summary>
    /// The Amazon Web Services services associated with the event. For example, EC2, RDS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("services")]
    public IReadOnlyList<string>? Services { get; init; }

    /// <summary>
    /// A list of event type category codes. Possible values are issue, accountNotification, or scheduledChange. Currently, the investigation value isn't supported at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeCategories")]
    public IReadOnlyList<EventTypeCategory>? EventTypeCategories { get; init; }

    /// <summary>
    /// A list of actionability values to filter event types. Possible values are ACTION_REQUIRED, ACTION_MAY_BE_REQUIRED and INFORMATIONAL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionabilities")]
    public IReadOnlyList<Actionability>? Actionabilities { get; init; }

    /// <summary>
    /// A list of persona classifications to filter event types. Possible values are OPERATIONS, SECURITY, and BILLING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personas")]
    public IReadOnlyList<Persona>? Personas { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventTypeFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventTypeCodes.ValueEquals(other.EventTypeCodes)
            && Services.ValueEquals(other.Services)
            && EventTypeCategories.ValueEquals(other.EventTypeCategories)
            && Actionabilities.ValueEquals(other.Actionabilities)
            && Personas.ValueEquals(other.Personas)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventTypeCodes);
        hash.AddValue(Services);
        hash.AddValue(EventTypeCategories);
        hash.AddValue(Actionabilities);
        hash.AddValue(Personas);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
