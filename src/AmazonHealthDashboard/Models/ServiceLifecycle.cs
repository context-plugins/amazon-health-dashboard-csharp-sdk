using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record ServiceLifecycle
{
    /// <summary>
    /// The name of the Amazon Web Services service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    /// <summary>
    /// The version of the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// A human-readable title for the lifecycle entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The recommended version to upgrade to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedVersion")]
    public string? RecommendedVersion { get; init; }

    /// <summary>
    /// The list of lifecycle events for this service version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleEvents")]
    public IReadOnlyList<LifecycleEvent>? LifecycleEvents { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceLifecycle? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && Version.ValueEquals(other.Version)
            && Title.ValueEquals(other.Title)
            && RecommendedVersion.ValueEquals(other.RecommendedVersion)
            && LifecycleEvents.ValueEquals(other.LifecycleEvents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(Version);
        hash.AddValue(Title);
        hash.AddValue(RecommendedVersion);
        hash.AddValue(LifecycleEvents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
