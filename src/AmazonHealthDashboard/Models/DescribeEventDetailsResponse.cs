using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record DescribeEventDetailsResponse
{
    /// <summary>
    /// Information about the events that could be retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successfulSet")]
    public IReadOnlyList<EventDetails>? SuccessfulSet { get; init; }

    /// <summary>
    /// Error messages for any events that could not be retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedSet")]
    public IReadOnlyList<EventDetailsErrorItem>? FailedSet { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEventDetailsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulSet.ValueEquals(other.SuccessfulSet)
            && FailedSet.ValueEquals(other.FailedSet)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulSet);
        hash.AddValue(FailedSet);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
