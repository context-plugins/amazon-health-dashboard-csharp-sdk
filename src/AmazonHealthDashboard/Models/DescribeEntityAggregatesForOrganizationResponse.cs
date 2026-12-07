using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record DescribeEntityAggregatesForOrganizationResponse
{
    /// <summary>
    /// The list of entity aggregates for each of the specified accounts that are affected by each of the specified events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationEntityAggregates")]
    public IReadOnlyList<OrganizationEntityAggregate>? OrganizationEntityAggregates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEntityAggregatesForOrganizationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganizationEntityAggregates.ValueEquals(other.OrganizationEntityAggregates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganizationEntityAggregates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
