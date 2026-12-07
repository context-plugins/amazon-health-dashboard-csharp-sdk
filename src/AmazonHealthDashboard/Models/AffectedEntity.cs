using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Models;

public record AffectedEntity
{
    /// <summary>
    /// The unique identifier for the entity. Format: arn:aws:health:entity-region:aws-account:entity/entity-id . Example: arn:aws:health:us-east-1:111222333444:entity/AVh5GGT7ul1arKr1sE1K
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityArn")]
    public string? EntityArn { get; init; }

    /// <summary>
    /// The unique identifier for the event. The event ARN has the arn:aws:health:event-region::event/SERVICE/EVENT_TYPE_CODE/EVENT_TYPE_PLUS_ID format. For example, an event ARN might look like the following: arn:aws:health:us-east-1::event/EC2/EC2_INSTANCE_RETIREMENT_SCHEDULED/EC2_INSTANCE_RETIREMENT_SCHEDULED_ABC123-DEF456
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventArn")]
    public string? EventArn { get; init; }

    /// <summary>
    /// The ID of the affected entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityValue")]
    public string? EntityValue { get; init; }

    /// <summary>
    /// The URL of the affected entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityUrl")]
    public string? EntityUrl { get; init; }

    /// <summary>
    /// The 12-digit Amazon Web Services account number that contains the affected entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// The most recent time that the entity was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    /// <summary>
    /// The most recent status of the entity affected by the event. The possible values are IMPAIRED, UNIMPAIRED, UNKNOWN, PENDING, and RESOLVED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public StatusCode? StatusCode { get; init; }

    /// <summary>
    /// A map of entity tags attached to the affected entity. Currently, the tags property isn't supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Additional metadata about the affected entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityMetadata")]
    public IReadOnlyDictionary<string, string>? EntityMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AffectedEntity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntityArn.ValueEquals(other.EntityArn)
            && EventArn.ValueEquals(other.EventArn)
            && EntityValue.ValueEquals(other.EntityValue)
            && EntityUrl.ValueEquals(other.EntityUrl)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && StatusCode.ValueEquals(other.StatusCode)
            && Tags.ValueEquals(other.Tags)
            && EntityMetadata.ValueEquals(other.EntityMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntityArn);
        hash.AddValue(EventArn);
        hash.AddValue(EntityValue);
        hash.AddValue(EntityUrl);
        hash.AddValue(AwsAccountId);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(StatusCode);
        hash.AddValue(Tags);
        hash.AddValue(EntityMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
