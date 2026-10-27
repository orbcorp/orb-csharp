using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Customers.Credits;
using Orb.Services.Customers.Credits;

namespace Orb.Services.Customers;

/// <summary>
/// The [Credit Ledger Entry resource](/product-catalog/prepurchase) models prepaid
/// credits within Orb.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ICreditService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICreditServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICreditService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    ILedgerService Ledger { get; }

    ITopUpService TopUps { get; }

    /// <summary>
    /// Returns a paginated list of unexpired, non-zero credit blocks for a customer.
    ///
    /// <para>If `include_all_blocks` is set to `true`, all credit blocks (including
    /// expired and depleted blocks) will be included in the response.</para>
    ///
    /// <para>Note that `currency` defaults to credits if not specified. To use a real
    /// world currency, set `currency` to an ISO 4217 string.</para>
    ///
    /// <para>Results can be filtered by the block's `effective_date` using the
    /// `effective_date[gte]`, `effective_date[gt]`, `effective_date[lt]`, and
    /// `effective_date[lte]` query parameters. This filters on when the credit block
    /// becomes effective, which may differ from creation time for backdated credits.</para>
    /// </summary>
    Task<CreditListPage> List(
        CreditListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(CreditListParams, CancellationToken)"/>
    Task<CreditListPage> List(
        string customerID,
        CreditListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a customer's credit balance in a single currency or custom
    /// pricing unit: the total available balance, the balance waiting on payment, and
    /// the next upcoming expiration.
    ///
    /// <para>`balance` is the sum of `balance` across the customer's `active` credit
    /// blocks, as listed by [Fetch customer credit
    /// balance](/api-reference/credit/fetch-customer-credit-balance). Expired,
    /// depleted, and voided blocks are not included. Blocks in `pending_payment` status
    /// are totaled in `pending_payment_balance` instead, and become available once
    /// their invoice is paid.</para>
    ///
    /// <para>Note that `currency` defaults to credits if not specified. To use a real
    /// world currency, set `currency` to an ISO 4217 string. A customer with no credits
    /// in that currency returns a balance of `0`.</para>
    /// </summary>
    Task<CreditFetchBalanceResponse> FetchBalance(
        CreditFetchBalanceParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchBalance(CreditFetchBalanceParams, CancellationToken)"/>
    Task<CreditFetchBalanceResponse> FetchBalance(
        string customerID,
        CreditFetchBalanceParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a customer's credit balance in a single currency or custom
    /// pricing unit: the total available balance, the balance waiting on payment, and
    /// the next upcoming expiration.
    ///
    /// <para>`balance` is the sum of `balance` across the customer's `active` credit
    /// blocks, as listed by [Fetch customer credit
    /// balance](/api-reference/credit/fetch-customer-credit-balance). Expired,
    /// depleted, and voided blocks are not included. Blocks in `pending_payment` status
    /// are totaled in `pending_payment_balance` instead, and become available once
    /// their invoice is paid.</para>
    ///
    /// <para>Note that `currency` defaults to credits if not specified. To use a real
    /// world currency, set `currency` to an ISO 4217 string. A customer with no credits
    /// in that currency returns a balance of `0`.</para>
    /// </summary>
    Task<CreditFetchBalanceByExternalIDResponse> FetchBalanceByExternalID(
        CreditFetchBalanceByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchBalanceByExternalID(CreditFetchBalanceByExternalIDParams, CancellationToken)"/>
    Task<CreditFetchBalanceByExternalIDResponse> FetchBalanceByExternalID(
        string externalCustomerID,
        CreditFetchBalanceByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a paginated list of unexpired, non-zero credit blocks for a customer.
    ///
    /// <para>If `include_all_blocks` is set to `true`, all credit blocks (including
    /// expired and depleted blocks) will be included in the response.</para>
    ///
    /// <para>Note that `currency` defaults to credits if not specified. To use a real
    /// world currency, set `currency` to an ISO 4217 string.</para>
    ///
    /// <para>Results can be filtered by the block's `effective_date` using the
    /// `effective_date[gte]`, `effective_date[gt]`, `effective_date[lt]`, and
    /// `effective_date[lte]` query parameters. This filters on when the credit block
    /// becomes effective, which may differ from creation time for backdated credits.</para>
    /// </summary>
    Task<CreditListByExternalIDPage> ListByExternalID(
        CreditListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListByExternalID(CreditListByExternalIDParams, CancellationToken)"/>
    Task<CreditListByExternalIDPage> ListByExternalID(
        string externalCustomerID,
        CreditListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICreditService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICreditServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICreditServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    ILedgerServiceWithRawResponse Ledger { get; }

    ITopUpServiceWithRawResponse TopUps { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/{customer_id}/credits</c>, but is otherwise the
    /// same as <see cref="ICreditService.List(CreditListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditListPage>> List(
        CreditListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(CreditListParams, CancellationToken)"/>
    Task<HttpResponse<CreditListPage>> List(
        string customerID,
        CreditListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/{customer_id}/credits/balance</c>, but is otherwise the
    /// same as <see cref="ICreditService.FetchBalance(CreditFetchBalanceParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditFetchBalanceResponse>> FetchBalance(
        CreditFetchBalanceParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchBalance(CreditFetchBalanceParams, CancellationToken)"/>
    Task<HttpResponse<CreditFetchBalanceResponse>> FetchBalance(
        string customerID,
        CreditFetchBalanceParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/external_customer_id/{external_customer_id}/credits/balance</c>, but is otherwise the
    /// same as <see cref="ICreditService.FetchBalanceByExternalID(CreditFetchBalanceByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditFetchBalanceByExternalIDResponse>> FetchBalanceByExternalID(
        CreditFetchBalanceByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchBalanceByExternalID(CreditFetchBalanceByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<CreditFetchBalanceByExternalIDResponse>> FetchBalanceByExternalID(
        string externalCustomerID,
        CreditFetchBalanceByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/external_customer_id/{external_customer_id}/credits</c>, but is otherwise the
    /// same as <see cref="ICreditService.ListByExternalID(CreditListByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditListByExternalIDPage>> ListByExternalID(
        CreditListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListByExternalID(CreditListByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<CreditListByExternalIDPage>> ListByExternalID(
        string externalCustomerID,
        CreditListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
