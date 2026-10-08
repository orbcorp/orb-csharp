using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Events.Backfills;

namespace Orb.Services.Events;

/// <summary>
/// The [Event](/core-concepts#event) resource represents a usage event that has been
/// created for a customer. Events are the core of Orb's usage-based billing model,
/// and are used to calculate the usage charges for a given billing period.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IBackfillService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBackfillServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBackfillService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Creating the backfill enables adding or replacing past events, even those that
    /// are older than the ingestion grace period. Performing a backfill in Orb involves
    /// 3 steps:
    ///
    /// <para>1. Create the backfill, specifying its parameters. 2.
    /// [Ingest](/api-reference/event/ingest-events) usage events, referencing the
    /// backfill (query parameter `backfill_id`). 3. [Close](close-backfill) the
    /// backfill, propagating the update in past usage throughout Orb.</para>
    ///
    /// <para>Changes from a backfill are not reflected until the backfill is closed, so
    /// you won’t need to worry about your customers seeing partially updated usage
    /// data. Backfills are also reversible, so you’ll be able to revert a backfill if
    /// you’ve made a mistake.</para>
    ///
    /// <para>This endpoint will return a backfill object, which contains an `id`. That
    /// `id` can then be used as the `backfill_id` query parameter to the event
    /// ingestion endpoint to associate ingested events with this backfill. The effects
    /// (e.g. updated usage graphs) of this backfill will not take place until the
    /// backfill is closed.</para>
    ///
    /// <para>If the `replace_existing_events` is `true`, existing events in the
    /// backfill's timeframe will be replaced with the newly ingested events associated
    /// with the backfill. If `false`, newly ingested events will be added to the
    /// existing events.</para>
    ///
    /// <para>If a `customer_id` or `external_customer_id` is specified, the backfill
    /// will only affect events for that customer. If neither is specified, the backfill
    /// will affect all customers.</para>
    ///
    /// <para>When `replace_existing_events` is `true`, this indicates that existing
    /// events in the timeframe should no longer be counted towards invoiced usage. In
    /// this scenario, the parameter `deprecation_filter` can be optionally added which
    /// enables filtering using [computed
    /// properties](/extensibility/advanced-metrics#computed-properties). The
    /// expressiveness of computed properties allows you to deprecate existing events
    /// based on both a period of time and specific property values. When
    /// `deprecation_filter` is provided, the timeframe may extend to `now` rather than
    /// the event reporting grace boundary. Matching events that arrive later with
    /// timestamps inside the timeframe will also be deprecated.</para>
    ///
    /// <para>A backfill may not overlap in timeframe with another backfill in a pending
    /// or pending_revert state for the same customer, or with any account-wide backfill
    /// in one of those states. Backfills scoped to different customers may have
    /// overlapping timeframes.</para>
    /// </summary>
    Task<BackfillCreateResponse> Create(
        BackfillCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a list of all backfills in a list format.
    ///
    /// <para>The list of backfills is ordered starting from the most recently created
    /// backfill. The response also includes
    /// [`pagination_metadata`](/api-reference/pagination), which lets the caller
    /// retrieve the next page of results if they exist.</para>
    ///
    /// <para>Use `customer_id` and `status` to filter the results.</para>
    /// </summary>
    Task<BackfillListPage> List(
        BackfillListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Closing a backfill makes the updated usage visible in Orb. Upon closing a
    /// backfill, Orb will asynchronously reflect the updated usage in invoice amounts
    /// and usage graphs. Once all of the updates are complete, the backfill's status
    /// will transition to `reflected`.
    /// </summary>
    Task<BackfillCloseResponse> Close(
        BackfillCloseParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Close(BackfillCloseParams, CancellationToken)"/>
    Task<BackfillCloseResponse> Close(
        string backfillID,
        BackfillCloseParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to fetch a backfill given an identifier.
    /// </summary>
    Task<BackfillFetchResponse> Fetch(
        BackfillFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(BackfillFetchParams, CancellationToken)"/>
    Task<BackfillFetchResponse> Fetch(
        string backfillID,
        BackfillFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reverting a backfill undoes all the effects of closing the backfill. If the
    /// backfill is reflected, the status will transition to `pending_revert` while the
    /// effects of the backfill are undone. Once all effects are undone, the backfill
    /// will transition to `reverted`.
    ///
    /// <para>If a backfill is reverted before its closed, no usage will be updated as a
    /// result of the backfill and it will immediately transition to `reverted`.</para>
    /// </summary>
    Task<BackfillRevertResponse> Revert(
        BackfillRevertParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Revert(BackfillRevertParams, CancellationToken)"/>
    Task<BackfillRevertResponse> Revert(
        string backfillID,
        BackfillRevertParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBackfillService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBackfillServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBackfillServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /events/backfills</c>, but is otherwise the
    /// same as <see cref="IBackfillService.Create(BackfillCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BackfillCreateResponse>> Create(
        BackfillCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /events/backfills</c>, but is otherwise the
    /// same as <see cref="IBackfillService.List(BackfillListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BackfillListPage>> List(
        BackfillListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /events/backfills/{backfill_id}/close</c>, but is otherwise the
    /// same as <see cref="IBackfillService.Close(BackfillCloseParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BackfillCloseResponse>> Close(
        BackfillCloseParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Close(BackfillCloseParams, CancellationToken)"/>
    Task<HttpResponse<BackfillCloseResponse>> Close(
        string backfillID,
        BackfillCloseParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /events/backfills/{backfill_id}</c>, but is otherwise the
    /// same as <see cref="IBackfillService.Fetch(BackfillFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BackfillFetchResponse>> Fetch(
        BackfillFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(BackfillFetchParams, CancellationToken)"/>
    Task<HttpResponse<BackfillFetchResponse>> Fetch(
        string backfillID,
        BackfillFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /events/backfills/{backfill_id}/revert</c>, but is otherwise the
    /// same as <see cref="IBackfillService.Revert(BackfillRevertParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BackfillRevertResponse>> Revert(
        BackfillRevertParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Revert(BackfillRevertParams, CancellationToken)"/>
    Task<HttpResponse<BackfillRevertResponse>> Revert(
        string backfillID,
        BackfillRevertParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
