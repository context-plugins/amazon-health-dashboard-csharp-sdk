using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Models.Enums;

namespace AmazonHealthDashboard.Models;

public record EntityAccountFilter
{
    /// <summary>
    /// The unique identifier for the event. The event ARN has the arn:aws:health:event-region::event/SERVICE/EVENT_TYPE_CODE/EVENT_TYPE_PLUS_ID format. For example, an event ARN might look like the following: arn:aws:health:us-east-1::event/EC2/EC2_INSTANCE_RETIREMENT_SCHEDULED/EC2_INSTANCE_RETIREMENT_SCHEDULED_ABC123-DEF456
    /// </summary>
    [JsonPropertyName("eventArn")]
    public required string EventArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The 12-digit Amazon Web Services account numbers that contains the affected entities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsAccountId")]
    public string? AwsAccountId { get; init; }

    /// <summary>
    /// A list of entity status codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCodes")]
    public IReadOnlyList<StatusCodeVariantJdpaso>? StatusCodes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EntityAccountFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventArn.ValueEquals(other.EventArn)
            && AwsAccountId.ValueEquals(other.AwsAccountId)
            && StatusCodes.ValueEquals(other.StatusCodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventArn);
        hash.AddValue(AwsAccountId);
        hash.AddValue(StatusCodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
