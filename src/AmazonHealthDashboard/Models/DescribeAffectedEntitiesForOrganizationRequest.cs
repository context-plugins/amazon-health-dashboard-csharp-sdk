using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonHealthDashboard.Core.Extensions;
using AmazonHealthDashboard.Core.Models;

namespace AmazonHealthDashboard.Models;

public record DescribeAffectedEntitiesForOrganizationRequest
{
    /// <summary>
    /// A JSON set of elements including the awsAccountId and the eventArn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationEntityFilters")]
    public IReadOnlyList<EventAccountFilter>? OrganizationEntityFilters { get; init; }

    /// <summary>
    /// The locale (language) to return information in. English (en) is the default and the only supported value at this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("locale")]
    public string? Locale { get; init; }

    /// <summary>
    /// If the results of a search are large, only a portion of the results are returned, and a nextToken pagination token is returned in the response. To retrieve the next batch of results, reissue the search request and include the returned token. When all results have been returned, the response does not contain a pagination token value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of items to return in one batch, between 1 and 100, inclusive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A JSON set of elements including the awsAccountId, eventArn and a set of statusCodes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationEntityAccountFilters")]
    public IReadOnlyList<EntityAccountFilter>? OrganizationEntityAccountFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAffectedEntitiesForOrganizationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrganizationEntityFilters.ValueEquals(other.OrganizationEntityFilters)
            && Locale.ValueEquals(other.Locale)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && OrganizationEntityAccountFilters.ValueEquals(other.OrganizationEntityAccountFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrganizationEntityFilters);
        hash.AddValue(Locale);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(OrganizationEntityAccountFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
