using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Models;

public record EventFilter
{
    /// <summary>
    /// A list of actionability values to filter events. Use this to filter events based on whether they require action (ACTION_REQUIRED), may require action (ACTION_MAY_BE_REQUIRED) or are informational (INFORMATIONAL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionabilities")]
    public IReadOnlyList<Actionability>? Actionabilities { get; init; }

    /// <summary>
    /// A list of event ARNs (unique identifiers). For example: "arn:aws:health:us-east-1::event/EC2/EC2_INSTANCE_RETIREMENT_SCHEDULED/EC2_INSTANCE_RETIREMENT_SCHEDULED_ABC123-CDE456", "arn:aws:health:us-west-1::event/EBS/AWS_EBS_LOST_VOLUME/AWS_EBS_LOST_VOLUME_CHI789_JKL101"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventArns")]
    public IReadOnlyList<string>? EventArns { get; init; }

    /// <summary>
    /// A list of unique identifiers for event types. For example, "AWS_EC2_SYSTEM_MAINTENANCE_EVENT","AWS_RDS_MAINTENANCE_SCHEDULED".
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
    /// A list of Amazon Web Services Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    /// <summary>
    /// A list of Amazon Web Services Availability Zones.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("availabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// A list of dates and times that the event began.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimes")]
    public IReadOnlyList<DateTimeRange>? StartTimes { get; init; }

    /// <summary>
    /// A list of dates and times that the event ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTimes")]
    public IReadOnlyList<DateTimeRange>? EndTimes { get; init; }

    /// <summary>
    /// A list of dates and times that the event was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTimes")]
    public IReadOnlyList<DateTimeRange>? LastUpdatedTimes { get; init; }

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
    /// A map of entity tags attached to the affected entity. Currently, the tags property isn't supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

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

    public virtual bool Equals(EventFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Actionabilities.ValueEquals(other.Actionabilities)
            && EventArns.ValueEquals(other.EventArns)
            && EventTypeCodes.ValueEquals(other.EventTypeCodes)
            && Services.ValueEquals(other.Services)
            && Regions.ValueEquals(other.Regions)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && StartTimes.ValueEquals(other.StartTimes)
            && EndTimes.ValueEquals(other.EndTimes)
            && LastUpdatedTimes.ValueEquals(other.LastUpdatedTimes)
            && EntityArns.ValueEquals(other.EntityArns)
            && EntityValues.ValueEquals(other.EntityValues)
            && EventTypeCategories.ValueEquals(other.EventTypeCategories)
            && Tags.ValueEquals(other.Tags)
            && EventStatusCodes.ValueEquals(other.EventStatusCodes)
            && Personas.ValueEquals(other.Personas)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Actionabilities);
        hash.AddValue(EventArns);
        hash.AddValue(EventTypeCodes);
        hash.AddValue(Services);
        hash.AddValue(Regions);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(StartTimes);
        hash.AddValue(EndTimes);
        hash.AddValue(LastUpdatedTimes);
        hash.AddValue(EntityArns);
        hash.AddValue(EntityValues);
        hash.AddValue(EventTypeCategories);
        hash.AddValue(Tags);
        hash.AddValue(EventStatusCodes);
        hash.AddValue(Personas);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
