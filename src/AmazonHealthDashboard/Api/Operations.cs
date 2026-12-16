using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonHealthDashboard.Core;
using AmazonHealthDashboard.Core.ErrorResponse;
using AmazonHealthDashboard.Core.Exceptions;
using AmazonHealthDashboard.Core.Models;
using AmazonHealthDashboard.Core.Request;
using AmazonHealthDashboard.Core.Response;
using AmazonHealthDashboard.Errors;
using AmazonHealthDashboard.Requests.Operations;

namespace AmazonHealthDashboard.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Describe Entity Aggregates For Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of entity aggregates for your Organizations that are affected by each of the specified events.
    /// </remarks>
    public Task DescribeEntityAggregatesForOrganization(DescribeEntityAggregatesForOrganizationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#DescribeEntityAggregatesForOrganization"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Entity Aggregates For Organization
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="RawError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of entity aggregates for your Organizations that are affected by each of the specified events.
    /// </remarks>
    public Task<ApiResult<VoidResponse, RawError>> DescribeEntityAggregatesForOrganizationAsResult(DescribeEntityAggregatesForOrganizationOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/#DescribeEntityAggregatesForOrganization"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Service Lifecycle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeServiceLifecycleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns lifecycle information for Amazon Web Services services, including end-of-life dates, version recommendations, and lifecycle events.
    /// </remarks>
    public Task DescribeServiceLifecycle(DescribeServiceLifecycleOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/#DescribeServiceLifecycle"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeServiceLifecycleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Service Lifecycle
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="DescribeServiceLifecycleError"/> instance.</returns>
    /// <remarks>
    /// Returns lifecycle information for Amazon Web Services services, including end-of-life dates, version recommendations, and lifecycle events.
    /// </remarks>
    public Task<ApiResult<VoidResponse, DescribeServiceLifecycleError>> DescribeServiceLifecycleAsResult(DescribeServiceLifecycleOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/#DescribeServiceLifecycle"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DescribeServiceLifecycleError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
