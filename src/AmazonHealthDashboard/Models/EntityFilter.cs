using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Models;

public record EntityFilter
{
    /// <summary>
    /// A list of event ARNs (unique identifiers). For example: "arn:aws:health:us-east-1::event/EC2/EC2_INSTANCE_RETIREMENT_SCHEDULED/EC2_INSTANCE_RETIREMENT_SCHEDULED_ABC123-CDE456", "arn:aws:health:us-west-1::event/EBS/AWS_EBS_LOST_VOLUME/AWS_EBS_LOST_VOLUME_CHI789_JKL101"
    /// </summary>
    [JsonPropertyName("eventArns")]
    public required IReadOnlyList<string> EventArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of entity ARNs (unique identifiers).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityArns")]
    public IReadOnlyList<string>? EntityArns { get; init; }

    /// <summary>
    /// A list of IDs for affected entities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityValues")]
    public IReadOnlyList<string>? EntityValues { get; init; }

    /// <summary>
    /// A list of the most recent dates and times that the entity was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTimes")]
    public IReadOnlyList<DateTimeRange>? LastUpdatedTimes { get; init; }

    /// <summary>
    /// A map of entity tags attached to the affected entity. Currently, the tags property isn't supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<string>? Tags { get; init; }

    /// <summary>
    /// A list of entity status codes (IMPAIRED, UNIMPAIRED, or UNKNOWN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCodes")]
    public IReadOnlyList<StatusCodeVariantJdpaso>? StatusCodes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EntityFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventArns.ValueEquals(other.EventArns)
            && EntityArns.ValueEquals(other.EntityArns)
            && EntityValues.ValueEquals(other.EntityValues)
            && LastUpdatedTimes.ValueEquals(other.LastUpdatedTimes)
            && Tags.ValueEquals(other.Tags)
            && StatusCodes.ValueEquals(other.StatusCodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventArns);
        hash.AddValue(EntityArns);
        hash.AddValue(EntityValues);
        hash.AddValue(LastUpdatedTimes);
        hash.AddValue(Tags);
        hash.AddValue(StatusCodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
