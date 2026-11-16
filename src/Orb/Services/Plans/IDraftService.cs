using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Plans;
using Orb.Models.Plans.Draft;

namespace Orb.Services.Plans;

/// <summary>
/// The [Plan](/core-concepts#plan-and-price) resource represents a plan that can
/// be subscribed to by a customer. Plans define the billing behavior of the subscription.
/// You can see more about how to configure prices in the [Price resource](/reference/price).
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IDraftService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IDraftServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDraftService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint discards the plan's draft version. Prices and adjustments the
    /// draft created stay in the Pricebook.
    /// </summary>
    Task Discard(DraftDiscardParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Discard(DraftDiscardParams, CancellationToken)"/>
    Task Discard(
        string planID,
        DraftDiscardParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the plan's unpublished draft version, with its changes
    /// applied on top of the latest published version. It returns a 404 if the plan has
    /// no draft.
    /// </summary>
    Task<PlanVersionDraft> Fetch(
        DraftFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(DraftFetchParams, CancellationToken)"/>
    Task<PlanVersionDraft> Fetch(
        string planID,
        DraftFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint publishes the plan's draft as the next numbered version. A draft
    /// that fails plan version validation is a 400 and is left as it was.
    /// </summary>
    Task<PlanVersion> Publish(
        DraftPublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Publish(DraftPublishParams, CancellationToken)"/>
    Task<PlanVersion> Publish(
        string planID,
        DraftPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint creates the plan's draft version or fully replaces its changes.
    /// The changes are always relative to the latest published version. A save replaces
    /// the draft; last write wins.
    /// </summary>
    Task<PlanVersionDraft> Save(
        DraftSaveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Save(DraftSaveParams, CancellationToken)"/>
    Task<PlanVersionDraft> Save(
        string planID,
        DraftSaveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IDraftService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IDraftServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDraftServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /plans/{plan_id}/draft</c>, but is otherwise the
    /// same as <see cref="IDraftService.Discard(DraftDiscardParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Discard(
        DraftDiscardParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Discard(DraftDiscardParams, CancellationToken)"/>
    Task<HttpResponse> Discard(
        string planID,
        DraftDiscardParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /plans/{plan_id}/draft</c>, but is otherwise the
    /// same as <see cref="IDraftService.Fetch(DraftFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PlanVersionDraft>> Fetch(
        DraftFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(DraftFetchParams, CancellationToken)"/>
    Task<HttpResponse<PlanVersionDraft>> Fetch(
        string planID,
        DraftFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /plans/{plan_id}/draft/publish</c>, but is otherwise the
    /// same as <see cref="IDraftService.Publish(DraftPublishParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PlanVersion>> Publish(
        DraftPublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Publish(DraftPublishParams, CancellationToken)"/>
    Task<HttpResponse<PlanVersion>> Publish(
        string planID,
        DraftPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /plans/{plan_id}/draft</c>, but is otherwise the
    /// same as <see cref="IDraftService.Save(DraftSaveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PlanVersionDraft>> Save(
        DraftSaveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Save(DraftSaveParams, CancellationToken)"/>
    Task<HttpResponse<PlanVersionDraft>> Save(
        string planID,
        DraftSaveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
