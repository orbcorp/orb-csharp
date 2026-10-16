using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.DimensionalPriceGroups.Prices;

namespace Orb.Services.DimensionalPriceGroups;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IPriceService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IPriceServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPriceService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create prices in a dimensional price group. Every price shares `item_id`,
    /// `cadence`, `currency`, and `model_type`. Tiered prices also share tier
    /// boundaries; each row supplies its own amounts. The request is one transaction.
    /// </summary>
    Task<PriceCreateResponse> Create(
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(PriceCreateParams, CancellationToken)"/>
    Task<PriceCreateResponse> Create(
        string dimensionalPriceGroupID,
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the prices in a dimensional price group. Subscription
    /// overrides are omitted. Archived prices are omitted unless `status` is `archived`
    /// or `all`.
    /// </summary>
    Task<PriceListPage> List(
        PriceListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(PriceListParams, CancellationToken)"/>
    Task<PriceListPage> List(
        string dimensionalPriceGroupID,
        PriceListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IPriceService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IPriceServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPriceServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /dimensional_price_groups/{dimensional_price_group_id}/prices</c>, but is otherwise the
    /// same as <see cref="IPriceService.Create(PriceCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PriceCreateResponse>> Create(
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(PriceCreateParams, CancellationToken)"/>
    Task<HttpResponse<PriceCreateResponse>> Create(
        string dimensionalPriceGroupID,
        PriceCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /dimensional_price_groups/{dimensional_price_group_id}/prices</c>, but is otherwise the
    /// same as <see cref="IPriceService.List(PriceListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PriceListPage>> List(
        PriceListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(PriceListParams, CancellationToken)"/>
    Task<HttpResponse<PriceListPage>> List(
        string dimensionalPriceGroupID,
        PriceListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
