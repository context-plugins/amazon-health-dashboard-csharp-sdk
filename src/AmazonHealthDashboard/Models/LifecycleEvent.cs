using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record LifecycleEvent
{
    /// <summary>
    /// The type of lifecycle event (for example, end-of-support, end-of-life).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleEventType")]
    public string? LifecycleEventType { get; init; }

    /// <summary>
    /// The date of the lifecycle event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date")]
    public DateTimeOffset? Date { get; init; }

    /// <summary>
    /// The Amazon Web Services Regions affected by this lifecycle event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    /// <summary>
    /// The potential impact risks associated with this lifecycle event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("impactRisks")]
    public IReadOnlyList<string>? ImpactRisks { get; init; }

    /// <summary>
    /// A description of the lifecycle event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LifecycleEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LifecycleEventType.ValueEquals(other.LifecycleEventType)
            && Date.ValueEquals(other.Date)
            && Regions.ValueEquals(other.Regions)
            && ImpactRisks.ValueEquals(other.ImpactRisks)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LifecycleEventType);
        hash.AddValue(Date);
        hash.AddValue(Regions);
        hash.AddValue(ImpactRisks);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
