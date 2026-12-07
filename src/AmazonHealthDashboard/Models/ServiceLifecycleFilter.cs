using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record ServiceLifecycleFilter
{
    /// <summary>
    /// The Amazon Web Services service name to filter by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
