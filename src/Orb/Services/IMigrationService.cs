using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Migrations;
using Migrations = Orb.Services.Migrations;

namespace Orb.Services;

/// <summary>
/// The [Plan](/core-concepts#plan-and-price) resource represents a plan that can
/// be subscribed to by a customer. Plans define the billing behavior of the subscription.
/// You can see more about how to configure prices in the [Price resource](/reference/price).
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IMigrationService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IMigrationServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMigrationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Migrations::ISubscriptionService Subscriptions { get; }

    /// <summary>
    /// This endpoint creates a migration of a plan's subscriptions to one of its
    /// versions. With `included_subscription_ids` it migrates exactly those
    /// subscriptions; otherwise it migrates the plan's subscriptions that match the
    /// filters. Each subscription is migrated asynchronously; fetch the migration to
    /// follow its status.
    /// </summary>
    Task<MigrationCreateResponse> Create(
        MigrationCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a migration identified by its ID.
    /// </summary>
    Task<MigrationRetrieveResponse> Retrieve(
        MigrationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(MigrationRetrieveParams, CancellationToken)"/>
    Task<MigrationRetrieveResponse> Retrieve(
        string migrationID,
        MigrationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a list of migrations across all plans in the account,
    /// optionally filtered by plan (`plan_id` or `external_plan_id`). The list of
    /// migrations is ordered starting from the most recently created migration. The
    /// response also includes pagination_metadata, which lets the caller retrieve the
    /// next page of results if they exist.
    /// </summary>
    Task<MigrationListPage> List(
        MigrationListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint cancels a migration identified by its ID.
    /// </summary>
    Task<MigrationCancelResponse> Cancel(
        MigrationCancelParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Cancel(MigrationCancelParams, CancellationToken)"/>
    Task<MigrationCancelResponse> Cancel(
        string migrationID,
        MigrationCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IMigrationService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IMigrationServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMigrationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Migrations::ISubscriptionServiceWithRawResponse Subscriptions { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /migrations</c>, but is otherwise the
    /// same as <see cref="IMigrationService.Create(MigrationCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MigrationCreateResponse>> Create(
        MigrationCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /migrations/{migration_id}</c>, but is otherwise the
    /// same as <see cref="IMigrationService.Retrieve(MigrationRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MigrationRetrieveResponse>> Retrieve(
        MigrationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(MigrationRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<MigrationRetrieveResponse>> Retrieve(
        string migrationID,
        MigrationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /migrations</c>, but is otherwise the
    /// same as <see cref="IMigrationService.List(MigrationListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MigrationListPage>> List(
        MigrationListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /migrations/{migration_id}/cancel</c>, but is otherwise the
    /// same as <see cref="IMigrationService.Cancel(MigrationCancelParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MigrationCancelResponse>> Cancel(
        MigrationCancelParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Cancel(MigrationCancelParams, CancellationToken)"/>
    Task<HttpResponse<MigrationCancelResponse>> Cancel(
        string migrationID,
        MigrationCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
