using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Models;

public record OrganizationEventFilter
{
    /// <summary>
    /// A list of actionability values to filter events. Use this to filter events based on whether they require action (ACTION_REQUIRED), may require action (ACTION_MAY_BE_REQUIRED) or are informational (INFORMATIONAL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionabilities")]
    public IReadOnlyList<Actionability>? Actionabilities { get; init; }

    /// <summary>
    /// A list of unique identifiers for event types. For example, "AWS_EC2_SYSTEM_MAINTENANCE_EVENT","AWS_RDS_MAINTENANCE_SCHEDULED".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeCodes")]
    public IReadOnlyList<string>? EventTypeCodes { get; init; }

    /// <summary>
    /// A list of 12-digit Amazon Web Services account numbers that contains the affected entities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountIds")]
    public IReadOnlyList<string>? AwsAccountIds { get; init; }

    /// <summary>
    /// The Amazon Web Services services associated with the event. For example, EC2, RDS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("services")]
    public IReadOnlyList<string>? Services { get; init; }

    /// <summary>
    /// A list of Amazon Web Services Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeRange? StartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeRange? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public DateTimeRange? LastUpdatedTime { get; init; }

    /// <summary>
    /// A list of entity ARNs (unique identifiers).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityArns")]
    public IReadOnlyList<string>? EntityArns { get; init; }

    /// <summary>
    /// A list of entity identifiers, such as EC2 instance IDs (i-34ab692e) or EBS volumes (vol-426ab23e).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityValues")]
    public IReadOnlyList<string>? EntityValues { get; init; }

    /// <summary>
    /// A list of event type category codes. Possible values are issue, accountNotification, or scheduledChange. Currently, the investigation value isn't supported at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventTypeCategories")]
    public IReadOnlyList<EventTypeCategory>? EventTypeCategories { get; init; }

    /// <summary>
    /// A list of event status codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventStatusCodes")]
    public IReadOnlyList<EventStatusCode>? EventStatusCodes { get; init; }

    /// <summary>
    /// A list of persona values to filter events. Use this to filter events based on their target audience: OPERATIONS, SECURITY, or BILLING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personas")]
    public IReadOnlyList<Persona>? Personas { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganizationEventFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Actionabilities.ValueEquals(other.Actionabilities)
            && EventTypeCodes.ValueEquals(other.EventTypeCodes)
            && AwsAccountIds.ValueEquals(other.AwsAccountIds)
            && Services.ValueEquals(other.Services)
            && Regions.ValueEquals(other.Regions)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && EntityArns.ValueEquals(other.EntityArns)
            && EntityValues.ValueEquals(other.EntityValues)
            && EventTypeCategories.ValueEquals(other.EventTypeCategories)
            && EventStatusCodes.ValueEquals(other.EventStatusCodes)
            && Personas.ValueEquals(other.Personas)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Actionabilities);
        hash.AddValue(EventTypeCodes);
        hash.AddValue(AwsAccountIds);
        hash.AddValue(Services);
        hash.AddValue(Regions);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(EntityArns);
        hash.AddValue(EntityValues);
        hash.AddValue(EventTypeCategories);
        hash.AddValue(EventStatusCodes);
        hash.AddValue(Personas);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
