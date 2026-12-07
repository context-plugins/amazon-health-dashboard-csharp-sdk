using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record EventDescription
{
    /// <summary>
    /// The most recent description of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestDescription")]
    public string? LatestDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
