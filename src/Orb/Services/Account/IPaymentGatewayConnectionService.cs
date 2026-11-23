using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Account.PaymentGatewayConnections;

namespace Orb.Services.Account;

/// <summary>
/// A payment gateway connection is one Stripe account or one Adyen merchant account
/// that a billing entity collects payments through.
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
    /// This endpoint returns the account's payment gateway connections with the billing
    /// entity each one collects for, ordered in descending order by creation time.
    /// </summary>
    Task<PaymentGatewayConnectionListPage> List(
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a payment gateway connection identified by its ID.
    /// </summary>
    Task<PaymentGatewayConnection> Fetch(
        PaymentGatewayConnectionFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(PaymentGatewayConnectionFetchParams, CancellationToken)"/>
    Task<PaymentGatewayConnection> Fetch(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionFetchParams? parameters = null,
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
    /// Returns a raw HTTP response for <c>get /account/payment_gateway_connections</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.List(PaymentGatewayConnectionListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PaymentGatewayConnectionListPage>> List(
        PaymentGatewayConnectionListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /account/payment_gateway_connections/{payment_gateway_connection_id}</c>, but is otherwise the
    /// same as <see cref="IPaymentGatewayConnectionService.Fetch(PaymentGatewayConnectionFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<PaymentGatewayConnection>> Fetch(
        PaymentGatewayConnectionFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(PaymentGatewayConnectionFetchParams, CancellationToken)"/>
    Task<HttpResponse<PaymentGatewayConnection>> Fetch(
        string paymentGatewayConnectionID,
        PaymentGatewayConnectionFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
