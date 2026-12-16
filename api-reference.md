# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonHealthDashboardClient](src/AmazonHealthDashboard/AmazonHealthDashboardClient.cs)

## AwsHealthApisAndNotifications

> Source: [AwsHealthApisAndNotifications](src/AmazonHealthDashboard/Api/AwsHealthApisAndNotifications.cs)

<details>
<summary><code>Task DescribeAffectedAccountsForOrganization(DescribeAffectedAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of accounts in the organization from Organizations that are affected by the provided event. For more information about the different types of Health events, see Event. Before you can call this operation, you must first enable Health to work with Organizations. To do this, call the EnableHealthServiceAccessForOrganization operation from your organization's management account. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeAffectedAccountsForOrganization(
        new DescribeAffectedAccountsForOrganizationOperationRequest
        {
            XAmzTarget = XAmzTarget.AwsHealth20160804DescribeAffectedAccountsForOrganization,
        });
}
catch (ApiException<DescribeAffectedAccountsForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeAffectedAccountsForOrganizationAsResult(
    new DescribeAffectedAccountsForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTarget.AwsHealth20160804DescribeAffectedAccountsForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAffectedAccountsForOrganizationOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeAffectedAccountsForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeAffectedAccountsForOrganizationError](src/AmazonHealthDashboard/Errors/DescribeAffectedAccountsForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAffectedAccountsForOrganizationError&gt;&gt; DescribeAffectedAccountsForOrganizationAsResult(DescribeAffectedAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAffectedEntities(DescribeAffectedEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of entities that have been affected by the specified events, based on the specified filter criteria. Entities can refer to individual customer resources, groups of customer resources, or any other construct, depending on the Amazon Web Services service. Events that have impact beyond that of the affected entities, or where the extent of impact is unknown, include at least one entity indicating this. At least one event ARN is required. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results. This operation supports resource-level permissions. You can use this operation to allow or deny access to specific Health events. For more information, see Resource- and action-based conditions in the Health User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeAffectedEntities(new DescribeAffectedEntitiesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAffectedEntities.AwsHealth20160804DescribeAffectedEntities,
    });
}
catch (ApiException<DescribeAffectedEntitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeAffectedEntitiesAsResult(
    new DescribeAffectedEntitiesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAffectedEntities.AwsHealth20160804DescribeAffectedEntities,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAffectedEntitiesOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeAffectedEntitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeAffectedEntitiesError](src/AmazonHealthDashboard/Errors/DescribeAffectedEntitiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAffectedEntitiesError&gt;&gt; DescribeAffectedEntitiesAsResult(DescribeAffectedEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAffectedEntitiesForOrganization(DescribeAffectedEntitiesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of entities that have been affected by one or more events for one or more accounts in your organization in Organizations, based on the filter criteria. Entities can refer to individual customer resources, groups of customer resources, or any other construct, depending on the Amazon Web Services service. At least one event Amazon Resource Name (ARN) and account ID are required. Before you can call this operation, you must first enable Health to work with Organizations. To do this, call the EnableHealthServiceAccessForOrganization operation from your organization's management account. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results. This operation doesn't support resource-level permissions. You can't use this operation to allow or deny access to specific Health events. For more information, see Resource- and action-based conditions in the Health User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeAffectedEntitiesForOrganization(
        new DescribeAffectedEntitiesForOrganizationOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeAffectedEntitiesForOrganization.AwsHealth20160804DescribeAffectedEntitiesForOrganization,
        });
}
catch (ApiException<DescribeAffectedEntitiesForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeAffectedEntitiesForOrganizationAsResult(
    new DescribeAffectedEntitiesForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAffectedEntitiesForOrganization.AwsHealth20160804DescribeAffectedEntitiesForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAffectedEntitiesForOrganizationOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeAffectedEntitiesForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeAffectedEntitiesForOrganizationError](src/AmazonHealthDashboard/Errors/DescribeAffectedEntitiesForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeAffectedEntitiesForOrganizationError&gt;&gt; DescribeAffectedEntitiesForOrganizationAsResult(DescribeAffectedEntitiesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEntityAggregates(DescribeEntityAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the number of entities that are affected by each of the specified events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEntityAggregates(new DescribeEntityAggregatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEntityAggregates.AwsHealth20160804DescribeEntityAggregates,
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEntityAggregatesAsResult(
    new DescribeEntityAggregatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEntityAggregates.AwsHealth20160804DescribeEntityAggregates,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEntityAggregatesOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEntityAggregatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonHealthDashboard/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEntityAggregatesAsResult(DescribeEntityAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventAggregates(DescribeEventAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the number of events of each event type (issue, scheduled change, and account notification). If no filter is specified, the counts of all events in each category are returned. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEventAggregates(new DescribeEventAggregatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventAggregates.AwsHealth20160804DescribeEventAggregates,
    });
}
catch (ApiException<DescribeEventAggregatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEventAggregatesAsResult(
    new DescribeEventAggregatesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventAggregates.AwsHealth20160804DescribeEventAggregates,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventAggregatesOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventAggregatesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeEventAggregatesError](src/AmazonHealthDashboard/Errors/DescribeEventAggregatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventAggregatesError&gt;&gt; DescribeEventAggregatesAsResult(DescribeEventAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventDetails(DescribeEventDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about one or more specified events. Information includes standard event data (Amazon Web Services Region, service, and so on, as returned by DescribeEvents), a detailed event description, and possible additional metadata that depends upon the nature of the event. Affected entities are not included. To retrieve the entities, use the DescribeAffectedEntities operation. If a specified event can't be retrieved, an error message is returned for that event. This operation supports resource-level permissions. You can use this operation to allow or deny access to specific Health events. For more information, see Resource- and action-based conditions in the Health User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEventDetails(new DescribeEventDetailsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventDetails.AwsHealth20160804DescribeEventDetails,
    });
}
catch (ApiException<DescribeEventDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEventDetailsAsResult(
    new DescribeEventDetailsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventDetails.AwsHealth20160804DescribeEventDetails,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventDetailsOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventDetailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeEventDetailsError](src/AmazonHealthDashboard/Errors/DescribeEventDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventDetailsError&gt;&gt; DescribeEventDetailsAsResult(DescribeEventDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventDetailsForOrganization(DescribeEventDetailsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about one or more specified events for one or more Amazon Web Services accounts in your organization. This information includes standard event data (such as the Amazon Web Services Region and service), an event description, and (depending on the event) possible metadata. This operation doesn't return affected entities, such as the resources related to the event. To return affected entities, use the DescribeAffectedEntitiesForOrganization operation. Before you can call this operation, you must first enable Health to work with Organizations. To do this, call the EnableHealthServiceAccessForOrganization operation from your organization's management account. When you call the DescribeEventDetailsForOrganization operation, specify the organizationEventDetailFilters object in the request. Depending on the Health event type, note the following differences: To return event details for a public event, you must specify a null value for the awsAccountId parameter. If you specify an account ID for a public event, Health returns an error message because public events aren't specific to an account. To return event details for an event that is specific to an account i

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEventDetailsForOrganization(
        new DescribeEventDetailsForOrganizationOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeEventDetailsForOrganization.AwsHealth20160804DescribeEventDetailsForOrganization,
        });
}
catch (ApiException<DescribeEventDetailsForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEventDetailsForOrganizationAsResult(
    new DescribeEventDetailsForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventDetailsForOrganization.AwsHealth20160804DescribeEventDetailsForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventDetailsForOrganizationOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventDetailsForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeEventDetailsForOrganizationError](src/AmazonHealthDashboard/Errors/DescribeEventDetailsForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventDetailsForOrganizationError&gt;&gt; DescribeEventDetailsForOrganizationAsResult(DescribeEventDetailsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventTypes(DescribeEventTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the event types that meet the specified filter criteria. You can use this API operation to find information about the Health event, such as the category, Amazon Web Services service, and event code. The metadata for each event appears in the EventType object. If you don't specify a filter criteria, the API operation returns all event types, in no particular order. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEventTypes(new DescribeEventTypesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventTypes.AwsHealth20160804DescribeEventTypes,
    });
}
catch (ApiException<DescribeEventTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEventTypesAsResult(
    new DescribeEventTypesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventTypes.AwsHealth20160804DescribeEventTypes,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventTypesOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeEventTypesError](src/AmazonHealthDashboard/Errors/DescribeEventTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventTypesError&gt;&gt; DescribeEventTypesAsResult(DescribeEventTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEvents(DescribeEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about events that meet the specified filter criteria. Events are returned in a summary form and do not include the detailed description, any additional metadata that depends on the event type, or any affected resources. To retrieve that information, use the DescribeEventDetails and DescribeAffectedEntities operations. If no filter criteria are specified, all events are returned. Results are sorted by lastModifiedTime, starting with the most recent event. When you call the DescribeEvents operation and specify an entity for the entityValues parameter, Health might return public events that aren't specific to that resource. For example, if you call DescribeEvents and specify an ID for an Amazon Elastic Compute Cloud (Amazon EC2) instance, Health might return events that aren't specific to that resource or service. To get events that are specific to a service, use the services parameter in the filter object. For more information, see Event. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEvents(new DescribeEventsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEvents.AwsHealth20160804DescribeEvents,
    });
}
catch (ApiException<DescribeEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEventsAsResult(new DescribeEventsOperationRequest
{
    XAmzTarget = XAmzTargetDescribeEvents.AwsHealth20160804DescribeEvents,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeEventsError](src/AmazonHealthDashboard/Errors/DescribeEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventsError&gt;&gt; DescribeEventsAsResult(DescribeEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventsForOrganization(DescribeEventsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about events across your organization in Organizations. You can use thefilters parameter to specify the events that you want to return. Events are returned in a summary form and don't include the affected accounts, detailed description, any additional metadata that depends on the event type, or any affected resources. To retrieve that information, use the following operations: DescribeAffectedAccountsForOrganization DescribeEventDetailsForOrganization DescribeAffectedEntitiesForOrganization If you don't specify a filter, the DescribeEventsForOrganizations returns all events across your organization. Results are sorted by lastModifiedTime, starting with the most recent event. For more information about the different types of Health events, see Event. Before you can call this operation, you must first enable Health to work with Organizations. To do this, call the EnableHealthServiceAccessForOrganization operation from your organization's management account. This API operation uses pagination. Specify the nextToken parameter in the next request to return more results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeEventsForOrganization(
        new DescribeEventsForOrganizationOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeEventsForOrganization.AwsHealth20160804DescribeEventsForOrganization,
        });
}
catch (ApiException<DescribeEventsForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeEventsForOrganizationAsResult(
    new DescribeEventsForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventsForOrganization.AwsHealth20160804DescribeEventsForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsForOrganizationOperationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventsForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeEventsForOrganizationError](src/AmazonHealthDashboard/Errors/DescribeEventsForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventsForOrganizationError&gt;&gt; DescribeEventsForOrganizationAsResult(DescribeEventsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeHealthServiceStatusForOrganization(DescribeHealthServiceStatusForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation provides status information on enabling or disabling Health to work with your organization. To call this operation, you must use the organization's management account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DescribeHealthServiceStatusForOrganization(
        new DescribeHealthServiceStatusForOrganizationRequest
        {
            XAmzTarget = XAmzTargetDescribeHealthServiceStatusForOrganization.AwsHealth20160804DescribeHealthServiceStatusForOrganization,
        });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DescribeHealthServiceStatusForOrganizationAsResult(
    new DescribeHealthServiceStatusForOrganizationRequest
    {
        XAmzTarget = XAmzTargetDescribeHealthServiceStatusForOrganization.AwsHealth20160804DescribeHealthServiceStatusForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeHealthServiceStatusForOrganizationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeHealthServiceStatusForOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonHealthDashboard/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeHealthServiceStatusForOrganizationAsResult(DescribeHealthServiceStatusForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableHealthServiceAccessForOrganization(DisableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables Health from working with Organizations. To call this operation, you must sign in to the organization's management account. For more information, see Aggregating Health events in the Health User Guide. This operation doesn't remove the service-linked role from the management account in your organization. You must use the IAM console, API, or Command Line Interface (CLI) to remove the service-linked role. For more information, see Deleting a Service-Linked Role in the IAM User Guide. You can also disable the organizational feature by using the Organizations DisableAWSServiceAccess API operation. After you call this operation, Health stops aggregating events for all other Amazon Web Services accounts in your organization. If you call the Health API operations for organizational view, Health returns an error. Health continues to aggregate health events for your Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.DisableHealthServiceAccessForOrganization(
        new DisableHealthServiceAccessForOrganizationRequest
        {
            XAmzTarget = XAmzTargetDisableHealthServiceAccessForOrganization.AwsHealth20160804DisableHealthServiceAccessForOrganization,
        });
}
catch (ApiException<DisableHealthServiceAccessForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.DisableHealthServiceAccessForOrganizationAsResult(
    new DisableHealthServiceAccessForOrganizationRequest
    {
        XAmzTarget = XAmzTargetDisableHealthServiceAccessForOrganization.AwsHealth20160804DisableHealthServiceAccessForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableHealthServiceAccessForOrganizationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DisableHealthServiceAccessForOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DisableHealthServiceAccessForOrganizationError](src/AmazonHealthDashboard/Errors/DisableHealthServiceAccessForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableHealthServiceAccessForOrganizationError&gt;&gt; DisableHealthServiceAccessForOrganizationAsResult(DisableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableHealthServiceAccessForOrganization(EnableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables Health to work with Organizations. You can use the organizational view feature to aggregate events from all Amazon Web Services accounts in your organization in a centralized location. This operation also creates a service-linked role for the management account in the organization. To call this operation, you must meet the following requirements: You must have a Business, Enterprise On-Ramp, or Enterprise Support plan from Amazon Web Services Support to use the Health API. If you call the Health API from an Amazon Web Services account that doesn't have a Business, Enterprise On-Ramp, or Enterprise Support plan, you receive a SubscriptionRequiredException error. You must have permission to call this operation from the organization's management account. For example IAM policies, see Health identity-based policy examples. If you don't have the required support plan, you can instead use the Health console to enable the organizational view feature. For more information, see Aggregating Health events in the Health User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsHealthApisAndNotifications.EnableHealthServiceAccessForOrganization(
        new EnableHealthServiceAccessForOrganizationRequest
        {
            XAmzTarget = XAmzTargetEnableHealthServiceAccessForOrganization.AwsHealth20160804EnableHealthServiceAccessForOrganization,
        });
}
catch (ApiException<EnableHealthServiceAccessForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsHealthApisAndNotifications.EnableHealthServiceAccessForOrganizationAsResult(
    new EnableHealthServiceAccessForOrganizationRequest
    {
        XAmzTarget = XAmzTargetEnableHealthServiceAccessForOrganization.AwsHealth20160804EnableHealthServiceAccessForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableHealthServiceAccessForOrganizationRequest](src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/EnableHealthServiceAccessForOrganizationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[EnableHealthServiceAccessForOrganizationError](src/AmazonHealthDashboard/Errors/EnableHealthServiceAccessForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableHealthServiceAccessForOrganizationError&gt;&gt; EnableHealthServiceAccessForOrganizationAsResult(EnableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonHealthDashboard/Api/Operations.cs)

<details>
<summary><code>Task DescribeEntityAggregatesForOrganization(DescribeEntityAggregatesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of entity aggregates for your Organizations that are affected by each of the specified events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEntityAggregatesForOrganization(
        new DescribeEntityAggregatesForOrganizationOperationRequest
        {
            XAmzTarget = XAmzTargetAwsHealthApIsAndNotificationsOperationsApi.AwsHealth20160804DescribeEntityAggregatesForOrganization,
        });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEntityAggregatesForOrganizationAsResult(
    new DescribeEntityAggregatesForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTargetAwsHealthApIsAndNotificationsOperationsApi.AwsHealth20160804DescribeEntityAggregatesForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEntityAggregatesForOrganizationOperationRequest](src/AmazonHealthDashboard/Requests/Operations/DescribeEntityAggregatesForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonHealthDashboard/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeEntityAggregatesForOrganizationAsResult(DescribeEntityAggregatesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServiceLifecycle(DescribeServiceLifecycleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns lifecycle information for Amazon Web Services services, including end-of-life dates, version recommendations, and lifecycle events.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeServiceLifecycle(new DescribeServiceLifecycleOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeServiceLifecycle.AwsHealth20160804DescribeServiceLifecycle,
    });
}
catch (ApiException<DescribeServiceLifecycleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeServiceLifecycleAsResult(new DescribeServiceLifecycleOperationRequest
{
    XAmzTarget = XAmzTargetDescribeServiceLifecycle.AwsHealth20160804DescribeServiceLifecycle,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServiceLifecycleOperationRequest](src/AmazonHealthDashboard/Requests/Operations/DescribeServiceLifecycleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonHealthDashboard/Core/Exceptions/ApiException.cs)&lt;[DescribeServiceLifecycleError](src/AmazonHealthDashboard/Errors/DescribeServiceLifecycleError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServiceLifecycleError&gt;&gt; DescribeServiceLifecycleAsResult(DescribeServiceLifecycleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

