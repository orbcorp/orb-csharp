using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Services.Customers;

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
public interface IPaymentGatewayConnectionService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IPaymentGatewayConnectionServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPaymentGatewayConnectionService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint maps the customer to a payment gateway connection. Orb charges the
    /// customer for a billing entity's invoices through the customer's first mapping
    /// for that billing entity; `is_default` moves that to this mapping when the
    /// customer already has one.
    /// </summary>
    Task<CustomerPaymentGatewayConnection> Create(
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(PaymentGatewayConnectionCreateParams, CancellationToken)"/>
    Task<CustomerPaymentGatewayConnection> Create(
        string customerID,
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates the customer's mapping to a payment gateway connection:
    /// the customer's ID in that account, and whether Orb charges the customer for the
    /// billing entity's invoices through it. Omitted fields keep their value.
    /// </summary>
    Task<CustomerPaymentGatewayConnection> Update(
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PaymentGatewayConnectionUpdateParams, CancellationToken)"/>
    Task<CustomerPaymentGatewayConnection> Update(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the customer's mappings to payment gateway connections,
    /// for example the customer's Stripe ID in each connected Stripe account. A
    /// customer has at most one mapping per connection, so the list is not paginated.
    /// </summary>
    Task<PaymentGatewayConnectionListResponse> List(
        PaymentGatewayConnectionListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(PaymentGatewayConnectionListParams, CancellationToken)"/>
    Task<PaymentGatewayConnectionListResponse> List(
        string customerID,
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint removes the customer's mapping to a payment gateway connection and
    /// returns it. Active subscriptions and unpaid invoices do not block it. If the
    /// mapping was the customer's default for the billing entity, the customer's oldest
    /// remaining mapping on that entity becomes the default. With no mapping left, the
    /// next charge goes through the billing entity's default connection.
    /// </summary>
    Task<CustomerPaymentGatewayConnection> Delete(
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(PaymentGatewayConnectionDeleteParams, CancellationToken)"/>
    Task<CustomerPaymentGatewayConnection> Delete(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint maps the customer to a payment gateway connection. Orb charges the
    /// customer for a billing entity's invoices through the customer's first mapping
    /// for that billing entity; `is_default` moves that to this mapping when the
    /// customer already has one.
    /// </summary>
    Task<CustomerPaymentGatewayConnection> CreateByExternalID(
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateByExternalID(PaymentGatewayConnectionCreateByExternalIDParams, CancellationToken)"/>
    Task<CustomerPaymentGatewayConnection> CreateByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint removes the customer's mapping to a payment gateway connection and
    /// returns it. Active subscriptions and unpaid invoices do not block it. If the
    /// mapping was the customer's default for the billing entity, the customer's oldest
    /// remaining mapping on that entity becomes the default. With no mapping left, the
    /// next charge goes through the billing entity's default connection.
    /// </summary>
    Task<CustomerPaymentGatewayConnection> DeleteByExternalID(
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="DeleteByExternalID(PaymentGatewayConnectionDeleteByExternalIDParams, CancellationToken)"/>
    Task<CustomerPaymentGatewayConnection> DeleteByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the customer's mappings to payment gateway connections,
    /// for example the customer's Stripe ID in each connected Stripe account. A
    /// customer has at most one mapping per connection, so the list is not paginated.
    /// </summary>
    Task<PaymentGatewayConnectionListByExternalIDResponse> ListByExternalID(
        PaymentGatewayConnectionListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListByExternalID(PaymentGatewayConnectionListByExternalIDParams, CancellationToken)"/>
    Task<PaymentGatewayConnectionListByExternalIDResponse> ListByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates the customer's mapping to a payment gateway connection:
    /// the customer's ID in that account, and whether Orb charges the customer for the
    /// billing entity's invoices through it. Omitted fields keep their value.
    /// </summary>
    Task<CustomerPaymentGatewayConnection> UpdateByExternalID(
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateByExternalID(PaymentGatewayConnectionUpdateByExternalIDParams, CancellationToken)"/>
    Task<CustomerPaymentGatewayConnection> UpdateByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IPaymentGatewayConnectionService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IPaymentGatewayConnectionServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPaymentGatewayConnectionServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/{customer_id}/payment_gateway_connections</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.Create(PaymentGatewayConnectionCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> Create(
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Create(PaymentGatewayConnectionCreateParams, CancellationToken)"/>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> Create(
        string customerID,
        PaymentGatewayConnectionCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /customers/{customer_id}/payment_gateway_connections/{payment_gateway_connection_id}</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.Update(PaymentGatewayConnectionUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> Update(
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PaymentGatewayConnectionUpdateParams, CancellationToken)"/>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> Update(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/{customer_id}/payment_gateway_connections</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.List(PaymentGatewayConnectionListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PaymentGatewayConnectionListResponse>> List(
        PaymentGatewayConnectionListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(PaymentGatewayConnectionListParams, CancellationToken)"/>
    Task<HttpResponse<PaymentGatewayConnectionListResponse>> List(
        string customerID,
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /customers/{customer_id}/payment_gateway_connections/{payment_gateway_connection_id}</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.Delete(PaymentGatewayConnectionDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> Delete(
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(PaymentGatewayConnectionDeleteParams, CancellationToken)"/>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> Delete(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/external_customer_id/{external_customer_id}/payment_gateway_connections</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.CreateByExternalID(PaymentGatewayConnectionCreateByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> CreateByExternalID(
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateByExternalID(PaymentGatewayConnectionCreateByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> CreateByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionCreateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /customers/external_customer_id/{external_customer_id}/payment_gateway_connections/{payment_gateway_connection_id}</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.DeleteByExternalID(PaymentGatewayConnectionDeleteByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> DeleteByExternalID(
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="DeleteByExternalID(PaymentGatewayConnectionDeleteByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> DeleteByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionDeleteByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/external_customer_id/{external_customer_id}/payment_gateway_connections</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.ListByExternalID(PaymentGatewayConnectionListByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PaymentGatewayConnectionListByExternalIDResponse>> ListByExternalID(
        PaymentGatewayConnectionListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListByExternalID(PaymentGatewayConnectionListByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<PaymentGatewayConnectionListByExternalIDResponse>> ListByExternalID(
        string externalCustomerID,
        PaymentGatewayConnectionListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /customers/external_customer_id/{external_customer_id}/payment_gateway_connections/{payment_gateway_connection_id}</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.UpdateByExternalID(PaymentGatewayConnectionUpdateByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> UpdateByExternalID(
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateByExternalID(PaymentGatewayConnectionUpdateByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<CustomerPaymentGatewayConnection>> UpdateByExternalID(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );
}
