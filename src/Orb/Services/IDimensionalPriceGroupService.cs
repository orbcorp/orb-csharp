using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.DimensionalPriceGroups;
using DimensionalPriceGroups = Orb.Services.DimensionalPriceGroups;

namespace Orb.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IDimensionalPriceGroupService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IDimensionalPriceGroupServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDimensionalPriceGroupService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    DimensionalPriceGroups::IExternalDimensionalPriceGroupIDService ExternalDimensionalPriceGroupID { get; }

    DimensionalPriceGroups::IPriceService Prices { get; }

    /// <summary>
    /// A dimensional price group is used to partition the result of a billable metric
    /// by a set of dimensions. Prices in a price group must specify the partition used
    /// to derive their usage.
    ///
    /// <para>For example, suppose we have a billable metric that measures the number of
    /// widgets used and we want to charge differently depending on the color of the
    /// widget. We can create a price group with a dimension "color" and two prices: one
    /// that charges \$10 per red widget and one that charges \$20 per blue widget.</para>
    /// </summary>
    Task<DimensionalPriceGroup> Create(
        DimensionalPriceGroupCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a dimensional price group identified by its ID. A
    /// dimensional price group partitions the result of a billable metric by a set of
    /// dimensions, and the prices in the group specify which partition their usage is
    /// derived from.
    /// </summary>
    Task<DimensionalPriceGroup> Retrieve(
        DimensionalPriceGroupRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(DimensionalPriceGroupRetrieveParams, CancellationToken)"/>
    Task<DimensionalPriceGroup> Retrieve(
        string dimensionalPriceGroupID,
        DimensionalPriceGroupRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint can be used to update the `external_dimensional_price_group_id`
    /// and `metadata` of an existing dimensional price group. Other fields on a
    /// dimensional price group are currently immutable.
    /// </summary>
    Task<DimensionalPriceGroup> Update(
        DimensionalPriceGroupUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(DimensionalPriceGroupUpdateParams, CancellationToken)"/>
    Task<DimensionalPriceGroup> Update(
        string dimensionalPriceGroupID,
        DimensionalPriceGroupUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a list of all dimensional price groups for an account. A
    /// dimensional price group partitions the result of a billable metric by a set of
    /// dimensions, and the prices in the group specify which partition their usage is
    /// derived from.
    ///
    /// <para>Filter with `billable_metric_id`. Each group includes `price_count`:
    /// non-archived prices in the group. Subscription overrides are not counted.</para>
    ///
    /// <para>The response also includes pagination_metadata, which lets the caller
    /// retrieve the next page of results if they exist.</para>
    /// </summary>
    Task<DimensionalPriceGroupListPage> List(
        DimensionalPriceGroupListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IDimensionalPriceGroupService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IDimensionalPriceGroupServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDimensionalPriceGroupServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    DimensionalPriceGroups::IExternalDimensionalPriceGroupIDServiceWithRawResponse ExternalDimensionalPriceGroupID { get; }

    DimensionalPriceGroups::IPriceServiceWithRawResponse Prices { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /dimensional_price_groups</c>, but is otherwise the
    /// same as <see cref="IDimensionalPriceGroupService.Create(DimensionalPriceGroupCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DimensionalPriceGroup>> Create(
        DimensionalPriceGroupCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /dimensional_price_groups/{dimensional_price_group_id}</c>, but is otherwise the
    /// same as <see cref="IDimensionalPriceGroupService.Retrieve(DimensionalPriceGroupRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DimensionalPriceGroup>> Retrieve(
        DimensionalPriceGroupRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(DimensionalPriceGroupRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<DimensionalPriceGroup>> Retrieve(
        string dimensionalPriceGroupID,
        DimensionalPriceGroupRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /dimensional_price_groups/{dimensional_price_group_id}</c>, but is otherwise the
    /// same as <see cref="IDimensionalPriceGroupService.Update(DimensionalPriceGroupUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DimensionalPriceGroup>> Update(
        DimensionalPriceGroupUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(DimensionalPriceGroupUpdateParams, CancellationToken)"/>
    Task<HttpResponse<DimensionalPriceGroup>> Update(
        string dimensionalPriceGroupID,
        DimensionalPriceGroupUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /dimensional_price_groups</c>, but is otherwise the
    /// same as <see cref="IDimensionalPriceGroupService.List(DimensionalPriceGroupListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DimensionalPriceGroupListPage>> List(
        DimensionalPriceGroupListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
