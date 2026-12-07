using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record DescribeEventDetailsForOrganizationRequest
{
    /// <summary>
    /// A set of JSON elements that includes the awsAccountId and the eventArn.
    /// </summary>
    [JsonPropertyName("organizationEventDetailFilters")]
    public required IReadOnlyList<EventAccountFilter> OrganizationEventDetailFilters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The locale (language) to return information in. English (en) is the default and the only supported value at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public string? Locale { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEventDetailsForOrganizationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganizationEventDetailFilters.ValueEquals(other.OrganizationEventDetailFilters)
            && Locale.ValueEquals(other.Locale)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganizationEventDetailFilters);
        hash.AddValue(Locale);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
