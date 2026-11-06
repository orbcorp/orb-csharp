using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.CreditBlocks;

namespace Orb.Services;

/// <summary>
/// The [Credit Ledger Entry resource](/product-catalog/prepurchase) models prepaid
/// credits within Orb.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ICreditBlockService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICreditBlockServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICreditBlockService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint returns a credit block identified by its block_id. A deleted
    /// credit block is returned with a `status` of `deleted` and a `balance` of 0.
    /// </summary>
    Task<CreditBlockRetrieveResponse> Retrieve(
        CreditBlockRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(CreditBlockRetrieveParams, CancellationToken)"/>
    Task<CreditBlockRetrieveResponse> Retrieve(
        string blockID,
        CreditBlockRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates the `metadata` of a credit block. Keys you pass are added
    /// to the block's existing metadata or overwrite the value already stored for that
    /// key, and setting a key to `null` removes it. Passing `null` for `metadata`
    /// clears all of the block's metadata. The block's `increment` entry in the
    /// [credits ledger](fetch-customer-credits-ledger) reports the block's metadata, so
    /// it shows the update too.
    ///
    /// <para>Other fields on a credit block cannot be changed through this endpoint.
    /// Deleted credit blocks return a 404.</para>
    /// </summary>
    Task<CreditBlockUpdateResponse> Update(
        CreditBlockUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CreditBlockUpdateParams, CancellationToken)"/>
    Task<CreditBlockUpdateResponse> Update(
        string blockID,
        CreditBlockUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint deletes a credit block by its ID.
    ///
    /// <para>When a credit block is deleted: - The block is removed from the customer's
    /// credit ledger. - Any usage of the credit block is reversed, and the ledger is
    /// replayed as if the block never existed. - If invoices were generated from the
    /// purchase of the credit block, they will be deleted if in draft status,   voided
    /// if issued, or a credit note will be issued if the invoice is paid.</para>
    ///
    /// <para>&lt;Note&gt; Issued invoices that had credits applied from this block will
    /// not be regenerated, but the ledger will reflect the state as if credits from the
    /// deleted block were never applied. &lt;/Note&gt;</para>
    /// </summary>
    Task Delete(CreditBlockDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(CreditBlockDeleteParams, CancellationToken)"/>
    Task Delete(
        string blockID,
        CreditBlockDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the credit block and its associated purchasing invoices.
    ///
    /// <para>If a credit block was purchased (as opposed to being manually added), this
    /// endpoint returns the invoices that were created to charge the customer for the
    /// credit block. For credit blocks with payment schedules spanning multiple periods
    /// (e.g., monthly payments over 12 months), multiple invoices will be returned.</para>
    ///
    /// <para>For credit blocks created by subscription allocation prices, this endpoint
    /// returns the subscription invoice containing the allocation line item that
    /// created the block.</para>
    ///
    /// <para>If the credit block was not purchased (e.g., manual increment), an empty
    /// invoices list is returned.</para>
    ///
    /// <para>**Note: This endpoint is currently experimental and its interface may
    /// change in future releases. Please contact support before building production
    /// integrations against this endpoint.**</para>
    /// </summary>
    Task<CreditBlockListInvoicesResponse> ListInvoices(
        CreditBlockListInvoicesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListInvoices(CreditBlockListInvoicesParams, CancellationToken)"/>
    Task<CreditBlockListInvoicesResponse> ListInvoices(
        string blockID,
        CreditBlockListInvoicesParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICreditBlockService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICreditBlockServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICreditBlockServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /credit_blocks/{block_id}</c>, but is otherwise the
    /// same as <see cref="ICreditBlockService.Retrieve(CreditBlockRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditBlockRetrieveResponse>> Retrieve(
        CreditBlockRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(CreditBlockRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<CreditBlockRetrieveResponse>> Retrieve(
        string blockID,
        CreditBlockRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /credit_blocks/{block_id}</c>, but is otherwise the
    /// same as <see cref="ICreditBlockService.Update(CreditBlockUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditBlockUpdateResponse>> Update(
        CreditBlockUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(CreditBlockUpdateParams, CancellationToken)"/>
    Task<HttpResponse<CreditBlockUpdateResponse>> Update(
        string blockID,
        CreditBlockUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /credit_blocks/{block_id}</c>, but is otherwise the
    /// same as <see cref="ICreditBlockService.Delete(CreditBlockDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        CreditBlockDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(CreditBlockDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string blockID,
        CreditBlockDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /credit_blocks/{block_id}/invoices</c>, but is otherwise the
    /// same as <see cref="ICreditBlockService.ListInvoices(CreditBlockListInvoicesParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CreditBlockListInvoicesResponse>> ListInvoices(
        CreditBlockListInvoicesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListInvoices(CreditBlockListInvoicesParams, CancellationToken)"/>
    Task<HttpResponse<CreditBlockListInvoicesResponse>> ListInvoices(
        string blockID,
        CreditBlockListInvoicesParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
