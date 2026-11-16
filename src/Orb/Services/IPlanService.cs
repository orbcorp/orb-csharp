using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Plans;
using Plans = Orb.Services.Plans;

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
public interface IPlanService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IPlanServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPlanService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Plans::IExternalPlanIDService ExternalPlanID { get; }

    Plans::IDraftService Draft { get; }

    Plans::IMigrationService Migrations { get; }

    /// <summary>
    /// This endpoint allows creation of plans including their prices.
    /// </summary>
    Task<Plan> Create(PlanCreateParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// This endpoint can be used to update the `name`, `external_plan_id`,
    /// `description`, and `metadata` of an existing plan. A plan's `name` cannot be
    /// empty.
    ///
    /// <para>Other fields on a plan are currently immutable.</para>
    /// </summary>
    Task<Plan> Update(PlanUpdateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Update(PlanUpdateParams, CancellationToken)"/>
    Task<Plan> Update(
        string planID,
        PlanUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a list of all [plans](/core-concepts#plan-and-price) for
    /// an account in a list format. The list of plans is ordered starting from the most
    /// recently created plan. The response also includes
    /// [`pagination_metadata`](/api-reference/pagination) which lets the caller
    /// retrieve the next page of results if they exist.
    /// </summary>
    Task<PlanListPage> List(
        PlanListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows the creation of a new plan version for an existing plan.
    /// </summary>
    Task<PlanVersion> CreatePlanVersion(
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreatePlanVersion(PlanCreatePlanVersionParams, CancellationToken)"/>
    Task<PlanVersion> CreatePlanVersion(
        string planID,
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to fetch [plan](/core-concepts#plan-and-price) details
    /// given a plan identifier. It returns information about the prices included in the
    /// plan and their configuration, as well as the product that the plan is attached
    /// to.
    ///
    /// <para>## Serialized prices Orb supports a few different pricing models out of
    /// the box. Each of these models is serialized differently in a given
    /// [Price](/core-concepts#plan-and-price) object. The `model_type` field determines
    /// the key for the configuration object that is present. A detailed explanation of
    /// price types can be found in the [Price schema](/core-concepts#plan-and-price).</para>
    ///
    /// <para>## Phases Orb supports plan phases, also known as contract ramps. For
    /// plans with phases, the serialized prices refer to all prices across all phases.</para>
    /// </summary>
    Task<Plan> Fetch(PlanFetchParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Fetch(PlanFetchParams, CancellationToken)"/>
    Task<Plan> Fetch(
        string planID,
        PlanFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to fetch a plan version. It returns the phases, prices,
    /// and adjustments present on this version of the plan.
    /// </summary>
    Task<PlanVersion> FetchPlanVersion(
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchPlanVersion(PlanFetchPlanVersionParams, CancellationToken)"/>
    Task<PlanVersion> FetchPlanVersion(
        string version,
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows setting the default version of a plan.
    /// </summary>
    Task<Plan> SetDefaultPlanVersion(
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SetDefaultPlanVersion(PlanSetDefaultPlanVersionParams, CancellationToken)"/>
    Task<Plan> SetDefaultPlanVersion(
        string planID,
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IPlanService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IPlanServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPlanServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Plans::IExternalPlanIDServiceWithRawResponse ExternalPlanID { get; }

    Plans::IDraftServiceWithRawResponse Draft { get; }

    Plans::IMigrationServiceWithRawResponse Migrations { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /plans</c>, but is otherwise the
    /// same as <see cref="IPlanService.Create(PlanCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plan>> Create(
        PlanCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /plans/{plan_id}</c>, but is otherwise the
    /// same as <see cref="IPlanService.Update(PlanUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plan>> Update(
        PlanUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PlanUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Plan>> Update(
        string planID,
        PlanUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /plans</c>, but is otherwise the
    /// same as <see cref="IPlanService.List(PlanListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PlanListPage>> List(
        PlanListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /plans/{plan_id}/versions</c>, but is otherwise the
    /// same as <see cref="IPlanService.CreatePlanVersion(PlanCreatePlanVersionParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PlanVersion>> CreatePlanVersion(
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreatePlanVersion(PlanCreatePlanVersionParams, CancellationToken)"/>
    Task<HttpResponse<PlanVersion>> CreatePlanVersion(
        string planID,
        PlanCreatePlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /plans/{plan_id}</c>, but is otherwise the
    /// same as <see cref="IPlanService.Fetch(PlanFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plan>> Fetch(
        PlanFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(PlanFetchParams, CancellationToken)"/>
    Task<HttpResponse<Plan>> Fetch(
        string planID,
        PlanFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /plans/{plan_id}/versions/{version}</c>, but is otherwise the
    /// same as <see cref="IPlanService.FetchPlanVersion(PlanFetchPlanVersionParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PlanVersion>> FetchPlanVersion(
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchPlanVersion(PlanFetchPlanVersionParams, CancellationToken)"/>
    Task<HttpResponse<PlanVersion>> FetchPlanVersion(
        string version,
        PlanFetchPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /plans/{plan_id}/set_default_version</c>, but is otherwise the
    /// same as <see cref="IPlanService.SetDefaultPlanVersion(PlanSetDefaultPlanVersionParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Plan>> SetDefaultPlanVersion(
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SetDefaultPlanVersion(PlanSetDefaultPlanVersionParams, CancellationToken)"/>
    Task<HttpResponse<Plan>> SetDefaultPlanVersion(
        string planID,
        PlanSetDefaultPlanVersionParams parameters,
        CancellationToken cancellationToken = default
    );
}
