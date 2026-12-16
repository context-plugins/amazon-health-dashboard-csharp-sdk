<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonHealthDashboard/Api/Operations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeEntityAggregatesForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEntityAggregatesForOrganization(DescribeEntityAggregatesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeEntityAggregatesForOrganizationAsResult(DescribeEntityAggregatesForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeEntityAggregatesForOrganizationOperationRequest` | `src/AmazonHealthDashboard/Requests/Operations/DescribeEntityAggregatesForOrganizationOperationRequest.cs` |
| `XAmzTargetAwsHealthApIsAndNotificationsOperationsApi` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetAwsHealthApIsAndNotificationsOperationsApi.cs` |

### DescribeServiceLifecycle

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServiceLifecycle(DescribeServiceLifecycleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServiceLifecycleError>> DescribeServiceLifecycleAsResult(DescribeServiceLifecycleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServiceLifecycleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServiceLifecycleOperationRequest` | `src/AmazonHealthDashboard/Requests/Operations/DescribeServiceLifecycleOperationRequest.cs` |
| `XAmzTargetDescribeServiceLifecycle` | `src/AmazonHealthDashboard/Models/Enums/XAmzTargetDescribeServiceLifecycle.cs` |
| `DescribeServiceLifecycleError` | `src/AmazonHealthDashboard/Errors/DescribeServiceLifecycleError.cs` |

