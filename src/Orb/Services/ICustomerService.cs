using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Customers;
using Orb.Services.Customers;

namespace Orb.Services;

/// <summary>
/// A customer is a buyer of your products, and the other party to the billing relationship.
///
/// <para>In Orb, customers are assigned system generated identifiers automatically,
/// but it's often desirable to have these match existing identifiers in your system.
/// To avoid having to denormalize Orb ID information, you can pass in an `external_customer_id`
/// with your own identifier. See [Customer ID Aliases](/events-and-metrics/customer-aliases)
/// for further information about how these aliases work in Orb.</para>
///
/// <para>In addition to having an identifier in your system, a customer may exist
/// in a payment provider solution like Stripe. Use the `payment_provider_id` and
/// the `payment_provider` enum field to express this mapping.</para>
///
/// <para>A customer also has a timezone (from the standard [IANA timezone database](https://www.iana.org/time-zones)),
/// which defaults to your account's timezone. See [Timezone localization](/essentials/timezones)
/// for information on what this timezone parameter influences within Orb.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICustomerServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICustomerService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    ICostService Costs { get; }

    ICreditService Credits { get; }

    IBalanceTransactionService BalanceTransactions { get; }

    IPaymentGatewayConnectionService PaymentGatewayConnections { get; }

    /// <summary>
    /// This operation is used to create an Orb customer, who is party to the core
    /// billing relationship. See [Customer](/core-concepts##customer) for an overview
    /// of the customer resource.
    ///
    /// <para>This endpoint is critical in the following Orb functionality: * Automated
    /// charges can be configured by setting `payment_provider` and
    /// `payment_provider_id` to automatically   issue invoices * [Customer ID
    /// Aliases](/events-and-metrics/customer-aliases) can be configured by setting
    /// `external_customer_id` * [Timezone localization](/essentials/timezones) can be
    /// configured on a per-customer basis by   setting the `timezone` parameter</para>
    /// </summary>
    Task<Customer> Create(
        CustomerCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint can be used to update the `payment_provider`,
    /// `payment_provider_id`, `name`, `email`, `email_delivery`, `tax_id`,
    /// `auto_collection`, `metadata`, `shipping_address`, `billing_address`,
    /// `additional_emails`, and `currency` of an existing customer. `currency` can only
    /// be set if it has not already been set on the customer. Other fields on a
    /// customer are currently immutable.
    /// </summary>
    Task<Customer> Update(
        CustomerUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CustomerUpdateParams, CancellationToken)"/>
    Task<Customer> Update(
        string customerID,
        CustomerUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a list of all customers for an account. The list of
    /// customers is ordered starting from the most recently created customer. This
    /// endpoint follows Orb's [standardized pagination
    /// format](/api-reference/pagination).
    ///
    /// <para>See [Customer](/core-concepts##customer) for an overview of the customer
    /// model.</para>
    /// </summary>
    Task<CustomerListPage> List(
        CustomerListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This performs a deletion of this customer, its subscriptions, and its invoices,
    /// provided the customer does not have any issued invoices. Customers with issued
    /// invoices cannot be deleted. This operation is irreversible. Note that this is a
    /// _soft_ deletion, but the data will be inaccessible through the API and Orb
    /// dashboard.
    ///
    /// <para>For a hard-deletion, please reach out to the Orb team directly.</para>
    ///
    /// <para>**Note**: This operation happens asynchronously and can be expected to
    /// take a few minutes to propagate to related resources. However, querying for the
    /// customer on subsequent GET requests while deletion is in process will reflect
    /// its deletion.</para>
    /// </summary>
    Task Delete(CustomerDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(CustomerDeleteParams, CancellationToken)"/>
    Task Delete(
        string customerID,
        CustomerDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a portal session for the customer, returning a short-lived URL that
    /// provides authenticated access to the customer's billing portal. The session
    /// expires after `expires_in_minutes` (default 60, max 180). By default, creating a
    /// new session invalidates any other active portal sessions for the customer; pass
    /// `invalidate_existing=false` to allow concurrent sessions.
    /// </summary>
    Task<CustomerCreatePortalSessionResponse> CreatePortalSession(
        CustomerCreatePortalSessionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreatePortalSession(CustomerCreatePortalSessionParams, CancellationToken)"/>
    Task<CustomerCreatePortalSessionResponse> CreatePortalSession(
        string customerID,
        CustomerCreatePortalSessionParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Creates a portal session for the customer, returning a short-lived URL that
    /// provides authenticated access to the customer's billing portal. The session
    /// expires after `expires_in_minutes` (default 60, max 180). By default, creating a
    /// new session invalidates any other active portal sessions for the customer; pass
    /// `invalidate_existing=false` to allow concurrent sessions.
    /// </summary>
    Task<CustomerCreatePortalSessionByExternalIDResponse> CreatePortalSessionByExternalID(
        CustomerCreatePortalSessionByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreatePortalSessionByExternalID(CustomerCreatePortalSessionByExternalIDParams, CancellationToken)"/>
    Task<CustomerCreatePortalSessionByExternalIDResponse> CreatePortalSessionByExternalID(
        string externalCustomerID,
        CustomerCreatePortalSessionByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to fetch customer details given an identifier. If the
    /// `Customer` is in the process of being deleted, only the properties `id` and
    /// `deleted: true` will be returned.
    ///
    /// <para>See the [Customer resource](/core-concepts#customer) for a full discussion
    /// of the Customer model.</para>
    /// </summary>
    Task<Customer> Fetch(
        CustomerFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(CustomerFetchParams, CancellationToken)"/>
    Task<Customer> Fetch(
        string customerID,
        CustomerFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to fetch customer details given an `external_customer_id`
    /// (see [Customer ID Aliases](/events-and-metrics/customer-aliases)).
    ///
    /// <para>Note that the resource and semantics of this endpoint exactly mirror [Get
    /// Customer](fetch-customer).</para>
    /// </summary>
    Task<Customer> FetchByExternalID(
        CustomerFetchByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchByExternalID(CustomerFetchByExternalIDParams, CancellationToken)"/>
    Task<Customer> FetchByExternalID(
        string externalCustomerID,
        CustomerFetchByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Resets the customer's permanent portal URL. The existing `portal_url` stops
    /// working immediately and the returned customer has a new `portal_url`.
    /// Short-lived URLs created with [Create portal
    /// session](create-customer-portal-session) are not affected.
    /// </summary>
    Task<Customer> ResetPortalUrl(
        CustomerResetPortalUrlParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ResetPortalUrl(CustomerResetPortalUrlParams, CancellationToken)"/>
    Task<Customer> ResetPortalUrl(
        string customerID,
        CustomerResetPortalUrlParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Resets the customer's permanent portal URL. The existing `portal_url` stops
    /// working immediately and the returned customer has a new `portal_url`.
    /// Short-lived URLs created with [Create portal
    /// session](create-customer-portal-session) are not affected.
    /// </summary>
    Task<Customer> ResetPortalUrlByExternalID(
        CustomerResetPortalUrlByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ResetPortalUrlByExternalID(CustomerResetPortalUrlByExternalIDParams, CancellationToken)"/>
    Task<Customer> ResetPortalUrlByExternalID(
        string externalCustomerID,
        CustomerResetPortalUrlByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sync Orb's payment methods for the customer with their gateway.
    ///
    /// <para>This method can be called before taking an action that may cause the
    /// customer to be charged, ensuring that the most up-to-date payment method is
    /// charged.</para>
    ///
    /// <para>**Note**: This functionality is currently only available for Stripe.</para>
    /// </summary>
    Task SyncPaymentMethodsFromGateway(
        CustomerSyncPaymentMethodsFromGatewayParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SyncPaymentMethodsFromGateway(CustomerSyncPaymentMethodsFromGatewayParams, CancellationToken)"/>
    Task SyncPaymentMethodsFromGateway(
        string customerID,
        CustomerSyncPaymentMethodsFromGatewayParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sync Orb's payment methods for the customer with their gateway.
    ///
    /// <para>This method can be called before taking an action that may cause the
    /// customer to be charged, ensuring that the most up-to-date payment method is
    /// charged.</para>
    ///
    /// <para>**Note**: This functionality is currently only available for Stripe.</para>
    /// </summary>
    Task SyncPaymentMethodsFromGatewayByExternalCustomerID(
        CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SyncPaymentMethodsFromGatewayByExternalCustomerID(CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams, CancellationToken)"/>
    Task SyncPaymentMethodsFromGatewayByExternalCustomerID(
        string externalCustomerID,
        CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint is used to update customer details given an `external_customer_id`
    /// (see [Customer ID Aliases](/events-and-metrics/customer-aliases)). Note that the
    /// resource and semantics of this endpoint exactly mirror [Update
    /// Customer](update-customer).
    /// </summary>
    Task<Customer> UpdateByExternalID(
        CustomerUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateByExternalID(CustomerUpdateByExternalIDParams, CancellationToken)"/>
    Task<Customer> UpdateByExternalID(
        string id,
        CustomerUpdateByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICustomerService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICustomerServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICustomerServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    ICostServiceWithRawResponse Costs { get; }

    ICreditServiceWithRawResponse Credits { get; }

    IBalanceTransactionServiceWithRawResponse BalanceTransactions { get; }

    IPaymentGatewayConnectionServiceWithRawResponse PaymentGatewayConnections { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers</c>, but is otherwise the
    /// same as <see cref="ICustomerService.Create(CustomerCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> Create(
        CustomerCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /customers/{customer_id}</c>, but is otherwise the
    /// same as <see cref="ICustomerService.Update(CustomerUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> Update(
        CustomerUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CustomerUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Customer>> Update(
        string customerID,
        CustomerUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers</c>, but is otherwise the
    /// same as <see cref="ICustomerService.List(CustomerListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerListPage>> List(
        CustomerListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /customers/{customer_id}</c>, but is otherwise the
    /// same as <see cref="ICustomerService.Delete(CustomerDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        CustomerDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(CustomerDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string customerID,
        CustomerDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/{customer_id}/portal_sessions</c>, but is otherwise the
    /// same as <see cref="ICustomerService.CreatePortalSession(CustomerCreatePortalSessionParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerCreatePortalSessionResponse>> CreatePortalSession(
        CustomerCreatePortalSessionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreatePortalSession(CustomerCreatePortalSessionParams, CancellationToken)"/>
    Task<HttpResponse<CustomerCreatePortalSessionResponse>> CreatePortalSession(
        string customerID,
        CustomerCreatePortalSessionParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/external_customer_id/{external_customer_id}/portal_sessions</c>, but is otherwise the
    /// same as <see cref="ICustomerService.CreatePortalSessionByExternalID(CustomerCreatePortalSessionByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<
        HttpResponse<CustomerCreatePortalSessionByExternalIDResponse>
    > CreatePortalSessionByExternalID(
        CustomerCreatePortalSessionByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreatePortalSessionByExternalID(CustomerCreatePortalSessionByExternalIDParams, CancellationToken)"/>
    Task<
        HttpResponse<CustomerCreatePortalSessionByExternalIDResponse>
    > CreatePortalSessionByExternalID(
        string externalCustomerID,
        CustomerCreatePortalSessionByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/{customer_id}</c>, but is otherwise the
    /// same as <see cref="ICustomerService.Fetch(CustomerFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> Fetch(
        CustomerFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(CustomerFetchParams, CancellationToken)"/>
    Task<HttpResponse<Customer>> Fetch(
        string customerID,
        CustomerFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/external_customer_id/{external_customer_id}</c>, but is otherwise the
    /// same as <see cref="ICustomerService.FetchByExternalID(CustomerFetchByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> FetchByExternalID(
        CustomerFetchByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchByExternalID(CustomerFetchByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<Customer>> FetchByExternalID(
        string externalCustomerID,
        CustomerFetchByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/{customer_id}/reset_portal_url</c>, but is otherwise the
    /// same as <see cref="ICustomerService.ResetPortalUrl(CustomerResetPortalUrlParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> ResetPortalUrl(
        CustomerResetPortalUrlParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ResetPortalUrl(CustomerResetPortalUrlParams, CancellationToken)"/>
    Task<HttpResponse<Customer>> ResetPortalUrl(
        string customerID,
        CustomerResetPortalUrlParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/external_customer_id/{external_customer_id}/reset_portal_url</c>, but is otherwise the
    /// same as <see cref="ICustomerService.ResetPortalUrlByExternalID(CustomerResetPortalUrlByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> ResetPortalUrlByExternalID(
        CustomerResetPortalUrlByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ResetPortalUrlByExternalID(CustomerResetPortalUrlByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<Customer>> ResetPortalUrlByExternalID(
        string externalCustomerID,
        CustomerResetPortalUrlByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/{customer_id}/sync_payment_methods_from_gateway</c>, but is otherwise the
    /// same as <see cref="ICustomerService.SyncPaymentMethodsFromGateway(CustomerSyncPaymentMethodsFromGatewayParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> SyncPaymentMethodsFromGateway(
        CustomerSyncPaymentMethodsFromGatewayParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SyncPaymentMethodsFromGateway(CustomerSyncPaymentMethodsFromGatewayParams, CancellationToken)"/>
    Task<HttpResponse> SyncPaymentMethodsFromGateway(
        string customerID,
        CustomerSyncPaymentMethodsFromGatewayParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/external_customer_id/{external_customer_id}/sync_payment_methods_from_gateway</c>, but is otherwise the
    /// same as <see cref="ICustomerService.SyncPaymentMethodsFromGatewayByExternalCustomerID(CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> SyncPaymentMethodsFromGatewayByExternalCustomerID(
        CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="SyncPaymentMethodsFromGatewayByExternalCustomerID(CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams, CancellationToken)"/>
    Task<HttpResponse> SyncPaymentMethodsFromGatewayByExternalCustomerID(
        string externalCustomerID,
        CustomerSyncPaymentMethodsFromGatewayByExternalCustomerIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /customers/external_customer_id/{external_customer_id}</c>, but is otherwise the
    /// same as <see cref="ICustomerService.UpdateByExternalID(CustomerUpdateByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Customer>> UpdateByExternalID(
        CustomerUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateByExternalID(CustomerUpdateByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<Customer>> UpdateByExternalID(
        string id,
        CustomerUpdateByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
