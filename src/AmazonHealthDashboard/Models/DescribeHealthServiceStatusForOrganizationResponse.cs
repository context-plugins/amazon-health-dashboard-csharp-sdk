using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record DescribeHealthServiceStatusForOrganizationResponse
{
    /// <summary>
    /// Information about the status of enabling or disabling the Health organizational view feature in your organization. Valid values are ENABLED | DISABLED | PENDING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthServiceAccessStatusForOrganization")]
    public string? HealthServiceAccessStatusForOrganization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
