using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record OrganizationEventDetails
{
    /// <summary>
    /// The 12-digit Amazon Web Services account numbers that contains the affected entities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event")]
    public Event? Event { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventDescription")]
    public EventDescription? EventDescription { get; init; }

    /// <summary>
    /// Additional metadata about the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventMetadata")]
    public IReadOnlyDictionary<string, string>? EventMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganizationEventDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AwsAccountId.ValueEquals(other.AwsAccountId)
            && Event.ValueEquals(other.Event)
            && EventDescription.ValueEquals(other.EventDescription)
            && EventMetadata.ValueEquals(other.EventMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AwsAccountId);
        hash.AddValue(Event);
        hash.AddValue(EventDescription);
        hash.AddValue(EventMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
