<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsHealthApisAndNotifications — operations

Accessor: `client.AwsHealthApisAndNotifications` · Source: `src/AmazonHealthDashboard/Api/AwsHealthApisAndNotifications.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeAffectedAccountsForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAffectedAccountsForOrganization(DescribeAffectedAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAffectedAccountsForOrganizationError>> DescribeAffectedAccountsForOrganizationAsResult(DescribeAffectedAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAffectedAccountsForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAffectedAccountsForOrganizationOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeAffectedAccountsForOrganizationOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonHealthDashboard/Models/Enums/XAmzTarget.cs` |
| `DescribeAffectedAccountsForOrganizationError` | `src/AmazonHealthDashboard/Errors/DescribeAffectedAccountsForOrganizationError.cs` |

### DescribeAffectedEntities

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAffectedEntities(DescribeAffectedEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAffectedEntitiesError>> DescribeAffectedEntitiesAsResult(DescribeAffectedEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAffectedEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAffectedEntitiesOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeAffectedEntitiesOperationRequest.cs` |
| `XAmzTargetDescribeAffectedEntities` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeAffectedEntities.cs` |
| `DescribeAffectedEntitiesError` | `src/AmazonHealthDashboard/Errors/DescribeAffectedEntitiesError.cs` |

### DescribeAffectedEntitiesForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAffectedEntitiesForOrganization(DescribeAffectedEntitiesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAffectedEntitiesForOrganizationError>> DescribeAffectedEntitiesForOrganizationAsResult(DescribeAffectedEntitiesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAffectedEntitiesForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAffectedEntitiesForOrganizationOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeAffectedEntitiesForOrganizationOperationRequest.cs` |
| `XAmzTargetDescribeAffectedEntitiesForOrganization` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeAffectedEntitiesForOrganization.cs` |
| `DescribeAffectedEntitiesForOrganizationError` | `src/AmazonHealthDashboard/Errors/DescribeAffectedEntitiesForOrganizationError.cs` |

### DescribeEntityAggregates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEntityAggregates(DescribeEntityAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEntityAggregatesAsResult(DescribeEntityAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEntityAggregatesOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEntityAggregatesOperationRequest.cs` |
| `XAmzTargetDescribeEntityAggregates` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEntityAggregates.cs` |

### DescribeEventAggregates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventAggregates(DescribeEventAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventAggregatesError>> DescribeEventAggregatesAsResult(DescribeEventAggregatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventAggregatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventAggregatesOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventAggregatesOperationRequest.cs` |
| `XAmzTargetDescribeEventAggregates` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEventAggregates.cs` |
| `DescribeEventAggregatesError` | `src/AmazonHealthDashboard/Errors/DescribeEventAggregatesError.cs` |

### DescribeEventDetails

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventDetails(DescribeEventDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventDetailsError>> DescribeEventDetailsAsResult(DescribeEventDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventDetailsOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventDetailsOperationRequest.cs` |
| `XAmzTargetDescribeEventDetails` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEventDetails.cs` |
| `DescribeEventDetailsError` | `src/AmazonHealthDashboard/Errors/DescribeEventDetailsError.cs` |

### DescribeEventDetailsForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventDetailsForOrganization(DescribeEventDetailsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventDetailsForOrganizationError>> DescribeEventDetailsForOrganizationAsResult(DescribeEventDetailsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventDetailsForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventDetailsForOrganizationOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventDetailsForOrganizationOperationRequest.cs` |
| `XAmzTargetDescribeEventDetailsForOrganization` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEventDetailsForOrganization.cs` |
| `DescribeEventDetailsForOrganizationError` | `src/AmazonHealthDashboard/Errors/DescribeEventDetailsForOrganizationError.cs` |

### DescribeEventTypes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventTypes(DescribeEventTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventTypesError>> DescribeEventTypesAsResult(DescribeEventTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventTypesOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventTypesOperationRequest.cs` |
| `XAmzTargetDescribeEventTypes` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEventTypes.cs` |
| `DescribeEventTypesError` | `src/AmazonHealthDashboard/Errors/DescribeEventTypesError.cs` |

### DescribeEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvents(DescribeEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventsError>> DescribeEventsAsResult(DescribeEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventsOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventsOperationRequest.cs` |
| `XAmzTargetDescribeEvents` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEvents.cs` |
| `DescribeEventsError` | `src/AmazonHealthDashboard/Errors/DescribeEventsError.cs` |

### DescribeEventsForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventsForOrganization(DescribeEventsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventsForOrganizationError>> DescribeEventsForOrganizationAsResult(DescribeEventsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventsForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventsForOrganizationOperationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeEventsForOrganizationOperationRequest.cs` |
| `XAmzTargetDescribeEventsForOrganization` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeEventsForOrganization.cs` |
| `DescribeEventsForOrganizationError` | `src/AmazonHealthDashboard/Errors/DescribeEventsForOrganizationError.cs` |

### DescribeHealthServiceStatusForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeHealthServiceStatusForOrganization(DescribeHealthServiceStatusForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeHealthServiceStatusForOrganizationAsResult(DescribeHealthServiceStatusForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeHealthServiceStatusForOrganizationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DescribeHealthServiceStatusForOrganizationRequest.cs` |
| `XAmzTargetDescribeHealthServiceStatusForOrganization` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeHealthServiceStatusForOrganization.cs` |

### DisableHealthServiceAccessForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DisableHealthServiceAccessForOrganization(DisableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableHealthServiceAccessForOrganizationError>> DisableHealthServiceAccessForOrganizationAsResult(DisableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableHealthServiceAccessForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableHealthServiceAccessForOrganizationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/DisableHealthServiceAccessForOrganizationRequest.cs` |
| `XAmzTargetDisableHealthServiceAccessForOrganization` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDisableHealthServiceAccessForOrganization.cs` |
| `DisableHealthServiceAccessForOrganizationError` | `src/AmazonHealthDashboard/Errors/DisableHealthServiceAccessForOrganizationError.cs` |

### EnableHealthServiceAccessForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `EnableHealthServiceAccessForOrganization(EnableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableHealthServiceAccessForOrganizationError>> EnableHealthServiceAccessForOrganizationAsResult(EnableHealthServiceAccessForOrganizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableHealthServiceAccessForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableHealthServiceAccessForOrganizationRequest` | `src/AmazonHealthDashboard/Requests/AwsHealthApisAndNotifications/EnableHealthServiceAccessForOrganizationRequest.cs` |
| `XAmzTargetEnableHealthServiceAccessForOrganization` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetEnableHealthServiceAccessForOrganization.cs` |
| `EnableHealthServiceAccessForOrganizationError` | `src/AmazonHealthDashboard/Errors/EnableHealthServiceAccessForOrganizationError.cs` |

