using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Alerts;

namespace Orb.Services;

/// <summary>
/// [Alerts within Orb](/product-catalog/configuring-alerts) monitor spending, usage,
/// or credit balance and trigger webhooks when a threshold is exceeded.
///
/// <para>Alerts created through the API can be scoped to either customers or subscriptions.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IAlertService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IAlertServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IAlertService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint retrieves an alert by its ID.
    /// </summary>
    Task<Alert> Retrieve(
        AlertRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(AlertRetrieveParams, CancellationToken)"/>
    Task<Alert> Retrieve(
        string alertID,
        AlertRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates the thresholds of an alert. On cost alerts it also updates
    /// `price_filters`, and on subscription-scoped grouped cost alerts
    /// `threshold_overrides`; omitting either leaves it unchanged, and an empty list
    /// clears it.
    /// </summary>
    Task<Alert> Update(AlertUpdateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Update(AlertUpdateParams, CancellationToken)"/>
    Task<Alert> Update(
        string alertConfigurationID,
        AlertUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a list of alerts within Orb.
    ///
    /// <para>The request must specify one of `customer_id`, `external_customer_id`, or
    /// `subscription_id`.</para>
    ///
    /// <para>If querying by subscription_id, the endpoint will return the subscription
    /// level alerts as well as the plan level alerts associated with the subscription.</para>
    ///
    /// <para>The list of alerts is ordered starting from the most recently created
    /// alert. This endpoint follows Orb's [standardized pagination
    /// format](/api-reference/pagination).</para>
    /// </summary>
    Task<AlertListPage> List(
        AlertListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint deletes a subscription or customer-scoped alert. The alert is
    /// soft-deleted: it stops firing immediately and no longer appears in fetch or list
    /// responses, while the underlying record is retained internally for audit.
    ///
    /// <para>Plan-level alerts cannot be deleted via the API — disable them instead
    /// (`POST /v1/alerts/{alert_configuration_id}/disable`). Their removal would need
    /// to be unwound from every subscription the alert was propagated to, which isn't
    /// supported yet.</para>
    /// </summary>
    Task Delete(AlertDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(AlertDeleteParams, CancellationToken)"/>
    Task Delete(
        string alertConfigurationID,
        AlertDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///  This endpoint creates a new alert to monitor a customer's credit balance. There are
    /// three types of alerts that can be scoped to  customers:
    /// `credit_balance_depleted`, `credit_balance_dropped`, and
    /// `credit_balance_recovered`. Customers can have a maximum  of one of each type of alert
    /// per [credit balance currency](/product-catalog/prepurchase). `credit_balance_dropped`
    /// alerts require a list of thresholds to be provided while `credit_balance_depleted`
    ///
    /// and `credit_balance_recovered` alerts do not require thresholds.
    ///
    /// <para>The first credit balance alert for a customer and currency records the
    /// customer's current balance, which later evaluations compare against to detect a
    /// drop, depletion or recovery. By default Orb computes that balance from live
    /// usage, which adds latency proportional to the customer's usage queries. Pass the
    /// `Orb-Cache-Control: cache` header to use the usage Orb has already processed
    /// instead. This is most useful when creating alerts for a customer you just
    /// created: they have no processed usage yet, so their starting balance is their
    /// credit grants, and Orb skips the usage queries. See [cached usage
    /// responses](/api-reference/cached-responses).</para>
    /// </summary>
    Task<Alert> CreateForCustomer(
        AlertCreateForCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForCustomer(AlertCreateForCustomerParams, CancellationToken)"/>
    Task<Alert> CreateForCustomer(
        string customerID,
        AlertCreateForCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    ///  This endpoint creates a new alert to monitor a customer's credit balance. There are
    /// three types of alerts that can be scoped to  customers:
    /// `credit_balance_depleted`, `credit_balance_dropped`, and
    /// `credit_balance_recovered`. Customers can have a maximum  of one of each type of alert
    /// per [credit balance currency](/product-catalog/prepurchase). `credit_balance_dropped`
    /// alerts require a list of thresholds to be provided while `credit_balance_depleted`
    ///
    /// and `credit_balance_recovered` alerts do not require thresholds.
    ///
    /// <para>The first credit balance alert for a customer and currency records the
    /// customer's current balance, which later evaluations compare against to detect a
    /// drop, depletion or recovery. By default Orb computes that balance from live
    /// usage, which adds latency proportional to the customer's usage queries. Pass the
    /// `Orb-Cache-Control: cache` header to use the usage Orb has already processed
    /// instead. This is most useful when creating alerts for a customer you just
    /// created: they have no processed usage yet, so their starting balance is their
    /// credit grants, and Orb skips the usage queries. See [cached usage
    /// responses](/api-reference/cached-responses).</para>
    /// </summary>
    Task<Alert> CreateForExternalCustomer(
        AlertCreateForExternalCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForExternalCustomer(AlertCreateForExternalCustomerParams, CancellationToken)"/>
    Task<Alert> CreateForExternalCustomer(
        string externalCustomerID,
        AlertCreateForExternalCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to create alerts at the plan level. Plan level alerts are
    /// automatically propagated to all subscriptions associated with the plan. These
    /// alerts are scoped to a specific plan version; if no version is specified, the
    /// active plan version is used.
    ///
    /// <para>Plan level alerts can be of three types: `usage_exceeded`,
    /// `cost_exceeded`, or `spend_exceeded`. A `usage_exceeded` alert is scoped to a
    /// particular metric and is triggered when the usage of that metric exceeds
    /// predefined thresholds during the current billing cycle. A `cost_exceeded` alert
    /// is triggered when the total amount due during the current billing cycle
    /// surpasses predefined thresholds. `cost_exceeded` alerts do not include burndown
    /// of pre-purchase credits. A `spend_exceeded` alert is triggered when the rated
    /// spend (the pricing subtotal, before invoice-level adjustments and credits)
    /// denominated in the alert's currency exceeds predefined thresholds during the
    /// current billing cycle; `price_filters` can scope which prices contribute. Each
    /// plan can have one `cost_exceeded` alert, one `usage_exceeded` alert per metric
    /// that is a part of the plan, and up to 50 `spend_exceeded` alerts, one per
    /// combination of currency and `price_filters`, so separate products can each have
    /// their own spend alert.</para>
    /// </summary>
    Task<Alert> CreateForPlan(
        AlertCreateForPlanParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForPlan(AlertCreateForPlanParams, CancellationToken)"/>
    Task<Alert> CreateForPlan(
        string planID,
        AlertCreateForPlanParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to create alerts at the subscription level.
    ///
    /// <para>Subscription level alerts can be one of three types: `usage_exceeded`,
    /// `cost_exceeded`, or `spend_exceeded`. A `usage_exceeded` alert is scoped to a
    /// particular metric and is triggered when the usage of that metric exceeds
    /// predefined thresholds during the current billing cycle. A `cost_exceeded` alert
    /// is triggered when the total amount due during the current billing cycle
    /// surpasses predefined thresholds. `cost_exceeded` alerts do not include burndown
    /// of pre-purchase credits. A `spend_exceeded` alert is triggered when the rated
    /// spend (the pricing subtotal, before invoice-level adjustments and credits)
    /// denominated in the alert's currency exceeds predefined thresholds during the
    /// current billing cycle; `price_filters` can scope which prices contribute. Each
    /// subscription can have one `cost_exceeded` alert, one `usage_exceeded` alert per
    /// metric that is a part of the subscription, and up to 50 `spend_exceeded` alerts,
    /// one per combination of currency and `price_filters`, so separate products can
    /// each have their own spend alert.</para>
    /// </summary>
    Task<Alert> CreateForSubscription(
        AlertCreateForSubscriptionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForSubscription(AlertCreateForSubscriptionParams, CancellationToken)"/>
    Task<Alert> CreateForSubscription(
        string subscriptionID,
        AlertCreateForSubscriptionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows you to disable an alert. To disable a plan-level alert for
    /// a specific subscription, you must include the `subscription_id`. The
    /// `subscription_id` is not required for customer or subscription level alerts.
    /// </summary>
    Task<Alert> Disable(
        AlertDisableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Disable(AlertDisableParams, CancellationToken)"/>
    Task<Alert> Disable(
        string alertConfigurationID,
        AlertDisableParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows you to enable an alert. To enable a plan-level alert for a
    /// specific subscription, you must include the `subscription_id`. The
    /// `subscription_id` is not required for customer or subscription level alerts.
    /// </summary>
    Task<Alert> Enable(AlertEnableParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Enable(AlertEnableParams, CancellationToken)"/>
    Task<Alert> Enable(
        string alertConfigurationID,
        AlertEnableParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IAlertService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IAlertServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IAlertServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /alerts/{alert_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.Retrieve(AlertRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> Retrieve(
        AlertRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(AlertRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> Retrieve(
        string alertID,
        AlertRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /alerts/{alert_configuration_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.Update(AlertUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> Update(
        AlertUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(AlertUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> Update(
        string alertConfigurationID,
        AlertUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /alerts</c>, but is otherwise the
    /// same as <see cref="IAlertService.List(AlertListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<AlertListPage>> List(
        AlertListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /alerts/{alert_configuration_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.Delete(AlertDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        AlertDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(AlertDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string alertConfigurationID,
        AlertDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /alerts/customer_id/{customer_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.CreateForCustomer(AlertCreateForCustomerParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> CreateForCustomer(
        AlertCreateForCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForCustomer(AlertCreateForCustomerParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> CreateForCustomer(
        string customerID,
        AlertCreateForCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /alerts/external_customer_id/{external_customer_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.CreateForExternalCustomer(AlertCreateForExternalCustomerParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> CreateForExternalCustomer(
        AlertCreateForExternalCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForExternalCustomer(AlertCreateForExternalCustomerParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> CreateForExternalCustomer(
        string externalCustomerID,
        AlertCreateForExternalCustomerParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /alerts/plan_id/{plan_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.CreateForPlan(AlertCreateForPlanParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> CreateForPlan(
        AlertCreateForPlanParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForPlan(AlertCreateForPlanParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> CreateForPlan(
        string planID,
        AlertCreateForPlanParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /alerts/subscription_id/{subscription_id}</c>, but is otherwise the
    /// same as <see cref="IAlertService.CreateForSubscription(AlertCreateForSubscriptionParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> CreateForSubscription(
        AlertCreateForSubscriptionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateForSubscription(AlertCreateForSubscriptionParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> CreateForSubscription(
        string subscriptionID,
        AlertCreateForSubscriptionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /alerts/{alert_configuration_id}/disable</c>, but is otherwise the
    /// same as <see cref="IAlertService.Disable(AlertDisableParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> Disable(
        AlertDisableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Disable(AlertDisableParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> Disable(
        string alertConfigurationID,
        AlertDisableParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /alerts/{alert_configuration_id}/enable</c>, but is otherwise the
    /// same as <see cref="IAlertService.Enable(AlertEnableParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Alert>> Enable(
        AlertEnableParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Enable(AlertEnableParams, CancellationToken)"/>
    Task<HttpResponse<Alert>> Enable(
        string alertConfigurationID,
        AlertEnableParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
