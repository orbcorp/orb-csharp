using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Account.BillingEntities;

namespace Orb.Services.Account;

/// <summary>
/// A billing entity is a legal entity an account invoices from, with its own legal
/// name, address and tax registrations.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IBillingEntityService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBillingEntityServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBillingEntityService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// This endpoint creates a billing entity: a legal entity the account invoices
    /// from, with its own legal name, address, tax registrations, and invoice settings.
    /// `external_billing_entity_id` cannot be changed after creation. This endpoint
    /// requires an admin API key.
    /// </summary>
    Task<BillingEntity> Create(
        BillingEntityCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates a billing entity, including the default one. Omitted
    /// fields keep their value. A change to the name, legal name, address, or tax
    /// registrations writes a new version of the billing entity; invoices already
    /// issued keep the version they were issued with. In `invoice_settings`, null
    /// clears a field so it inherits the account's setting; the default billing entity
    /// accepts only `memo` and `net_terms`. An archived billing entity cannot be
    /// updated until it is unarchived. This endpoint requires an admin API key.
    ///
    /// <para>`payment_gateway_connections` is the full set of connections the billing
    /// entity collects payments through; a connection left out is disconnected from the
    /// billing entity. If a payment through a connection left out is still in progress,
    /// the whole update is rejected and can be retried once the payment finishes.</para>
    /// </summary>
    Task<BillingEntity> Update(
        BillingEntityUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BillingEntityUpdateParams, CancellationToken)"/>
    Task<BillingEntity> Update(
        string billingEntityID,
        BillingEntityUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns the account's billing entities, including the default
    /// billing entity (`is_default: true`), ordered in descending order by creation
    /// time.
    /// </summary>
    Task<BillingEntityListPage> List(
        BillingEntityListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint archives a billing entity. An archived billing entity cannot be
    /// updated; invoices already issued keep it. The default billing entity cannot be
    /// archived. Archiving a billing entity that is already archived returns it
    /// unchanged. This endpoint requires an admin API key.
    /// </summary>
    Task<BillingEntity> Archive(
        BillingEntityArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BillingEntityArchiveParams, CancellationToken)"/>
    Task<BillingEntity> Archive(
        string billingEntityID,
        BillingEntityArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint archives a billing entity. An archived billing entity cannot be
    /// updated; invoices already issued keep it. The default billing entity cannot be
    /// archived. Archiving a billing entity that is already archived returns it
    /// unchanged. This endpoint requires an admin API key.
    /// </summary>
    Task<BillingEntity> ArchiveByExternalID(
        BillingEntityArchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ArchiveByExternalID(BillingEntityArchiveByExternalIDParams, CancellationToken)"/>
    Task<BillingEntity> ArchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityArchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a billing entity identified by its ID, or by the
    /// `external_billing_entity_id` set when it was created.
    /// </summary>
    Task<BillingEntity> Fetch(
        BillingEntityFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(BillingEntityFetchParams, CancellationToken)"/>
    Task<BillingEntity> Fetch(
        string billingEntityID,
        BillingEntityFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint returns a billing entity identified by its ID, or by the
    /// `external_billing_entity_id` set when it was created.
    /// </summary>
    Task<BillingEntity> FetchByExternalID(
        BillingEntityFetchByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchByExternalID(BillingEntityFetchByExternalIDParams, CancellationToken)"/>
    Task<BillingEntity> FetchByExternalID(
        string externalBillingEntityID,
        BillingEntityFetchByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint restores an archived billing entity to active. Unarchiving an
    /// active billing entity returns it unchanged. This endpoint requires an admin API
    /// key.
    /// </summary>
    Task<BillingEntity> Unarchive(
        BillingEntityUnarchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Unarchive(BillingEntityUnarchiveParams, CancellationToken)"/>
    Task<BillingEntity> Unarchive(
        string billingEntityID,
        BillingEntityUnarchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint restores an archived billing entity to active. Unarchiving an
    /// active billing entity returns it unchanged. This endpoint requires an admin API
    /// key.
    /// </summary>
    Task<BillingEntity> UnarchiveByExternalID(
        BillingEntityUnarchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UnarchiveByExternalID(BillingEntityUnarchiveByExternalIDParams, CancellationToken)"/>
    Task<BillingEntity> UnarchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityUnarchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint updates a billing entity, including the default one. Omitted
    /// fields keep their value. A change to the name, legal name, address, or tax
    /// registrations writes a new version of the billing entity; invoices already
    /// issued keep the version they were issued with. In `invoice_settings`, null
    /// clears a field so it inherits the account's setting; the default billing entity
    /// accepts only `memo` and `net_terms`. An archived billing entity cannot be
    /// updated until it is unarchived. This endpoint requires an admin API key.
    ///
    /// <para>`payment_gateway_connections` is the full set of connections the billing
    /// entity collects payments through; a connection left out is disconnected from the
    /// billing entity. If a payment through a connection left out is still in progress,
    /// the whole update is rejected and can be retried once the payment finishes.</para>
    /// </summary>
    Task<BillingEntity> UpdateByExternalID(
        BillingEntityUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateByExternalID(BillingEntityUpdateByExternalIDParams, CancellationToken)"/>
    Task<BillingEntity> UpdateByExternalID(
        string externalBillingEntityID,
        BillingEntityUpdateByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBillingEntityService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBillingEntityServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBillingEntityServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /account/billing_entities</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.Create(BillingEntityCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> Create(
        BillingEntityCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /account/billing_entities/{billing_entity_id}</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.Update(BillingEntityUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> Update(
        BillingEntityUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BillingEntityUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> Update(
        string billingEntityID,
        BillingEntityUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /account/billing_entities</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.List(BillingEntityListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntityListPage>> List(
        BillingEntityListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /account/billing_entities/{billing_entity_id}/archive</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.Archive(BillingEntityArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> Archive(
        BillingEntityArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BillingEntityArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> Archive(
        string billingEntityID,
        BillingEntityArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /account/billing_entities/external_billing_entity_id/{external_billing_entity_id}/archive</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.ArchiveByExternalID(BillingEntityArchiveByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> ArchiveByExternalID(
        BillingEntityArchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ArchiveByExternalID(BillingEntityArchiveByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> ArchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityArchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /account/billing_entities/{billing_entity_id}</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.Fetch(BillingEntityFetchParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> Fetch(
        BillingEntityFetchParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Fetch(BillingEntityFetchParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> Fetch(
        string billingEntityID,
        BillingEntityFetchParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /account/billing_entities/external_billing_entity_id/{external_billing_entity_id}</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.FetchByExternalID(BillingEntityFetchByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> FetchByExternalID(
        BillingEntityFetchByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="FetchByExternalID(BillingEntityFetchByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> FetchByExternalID(
        string externalBillingEntityID,
        BillingEntityFetchByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /account/billing_entities/{billing_entity_id}/unarchive</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.Unarchive(BillingEntityUnarchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> Unarchive(
        BillingEntityUnarchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Unarchive(BillingEntityUnarchiveParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> Unarchive(
        string billingEntityID,
        BillingEntityUnarchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /account/billing_entities/external_billing_entity_id/{external_billing_entity_id}/unarchive</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.UnarchiveByExternalID(BillingEntityUnarchiveByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> UnarchiveByExternalID(
        BillingEntityUnarchiveByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UnarchiveByExternalID(BillingEntityUnarchiveByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> UnarchiveByExternalID(
        string externalBillingEntityID,
        BillingEntityUnarchiveByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /account/billing_entities/external_billing_entity_id/{external_billing_entity_id}</c>, but is otherwise the
    /// same as <see cref="IBillingEntityService.UpdateByExternalID(BillingEntityUpdateByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BillingEntity>> UpdateByExternalID(
        BillingEntityUpdateByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateByExternalID(BillingEntityUpdateByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<BillingEntity>> UpdateByExternalID(
        string externalBillingEntityID,
        BillingEntityUpdateByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
