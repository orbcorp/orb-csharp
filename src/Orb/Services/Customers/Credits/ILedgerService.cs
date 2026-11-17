using System;
using System.Threading;
using System.Threading.Tasks;
using Orb.Core;
using Orb.Models.Customers.Credits.Ledger;

namespace Orb.Services.Customers.Credits;

/// <summary>
/// The [Credit Ledger Entry resource](/product-catalog/prepurchase) models prepaid
/// credits within Orb.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ILedgerService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ILedgerServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ILedgerService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// The credits ledger provides _auditing_ functionality over Orb's credits system
    /// with a list of actions that have taken place to modify a customer's credit
    /// balance. This [paginated endpoint](/api-reference/pagination) lists these
    /// entries, starting from the most recent ledger entry.
    ///
    /// <para>More details on using Orb's real-time credit feature are
    /// [here](/product-catalog/prepurchase).</para>
    ///
    /// <para>There are four major types of modifications to credit balance, detailed
    /// below.</para>
    ///
    /// <para>## Increment Credits (which optionally expire on a future date) can be
    /// added via the API ([Add Ledger Entry](create-ledger-entry)). The ledger entry
    /// for such an action will always contain the total eligible starting and ending
    /// balance for the customer at the time the entry was added to the ledger.</para>
    ///
    /// <para>## Decrement Deductions can occur as a result of an API call to create a
    /// ledger entry (see [Add Ledger Entry](create-ledger-entry)), or automatically as
    /// a result of incurring usage. Both ledger entries present the `decrement` entry
    /// type.</para>
    ///
    /// <para>As usage for a customer is reported into Orb, credits may be deducted
    /// according to the customer's plan configuration. An automated deduction of this
    /// type will result in a ledger entry, also with a starting and ending balance.
    /// Each day's usage for a particular price, invoice, and block will be grouped into
    /// a single entry.</para>
    ///
    /// <para>By default, Orb uses an algorithm that automatically deducts from the
    /// *soonest expiring credit block* first in order to ensure that all credits are
    /// utilized appropriately. As an example, if trial credits with an expiration date
    /// of 2 weeks from now are present for a customer, they will be used before any
    /// deductions take place from a non-expiring credit block.</para>
    ///
    /// <para>If there are multiple blocks with the same expiration date, Orb will
    /// deduct from the block with the *lower cost basis* first (e.g. trial credits with
    /// a \$0 cost basis before paid credits with a \$5.00 cost basis).</para>
    ///
    /// <para>It's also possible for a single usage event's deduction to _span_ credit
    /// blocks. In this case, Orb will deduct from the next block, ending at the credit
    /// block which consists of unexpiring credits. Each of these deductions will lead
    /// to a _separate_ ledger entry, one per credit block that is deducted from. By
    /// default, the customer's total credit balance in Orb can be negative as a result
    /// of a decrement.</para>
    ///
    /// <para>## Expiration change The expiry of credits can be changed as a result of
    /// the API (See [Add Ledger Entry](create-ledger-entry)). This will create a ledger
    /// entry that specifies the balance as well as the initial and target expiry dates.</para>
    ///
    /// <para>Note that for this entry type, `starting_balance` will equal
    /// `ending_balance`, and the `amount` represents the balance transferred. The
    /// credit block linked to the ledger entry is the source credit block from which
    /// there was an expiration change.</para>
    ///
    /// <para>## Credits expiry When a set of credits expire on pre-set expiration date,
    /// the customer's balance automatically reflects this change and adds an entry to
    /// the ledger indicating this event. Note that credit expiry should always happen
    /// close to a date boundary in the customer's timezone.</para>
    ///
    /// <para>## Void initiated Credit blocks can be voided via the API. The `amount` on
    /// this entry corresponds to the number of credits that were remaining in the block
    /// at time of void. `void_reason` will be populated if the void is created with a
    /// reason.</para>
    ///
    /// <para>## Void When a set of credits is voided, the customer's balance
    /// automatically reflects this change and adds an entry to the ledger indicating
    /// this event.</para>
    ///
    /// <para>## Amendment When credits are added to a customer's balance as a result of
    /// a correction, this entry will be added to the ledger to indicate the adjustment
    /// of credits.</para>
    /// </summary>
    Task<LedgerListPage> List(
        LedgerListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(LedgerListParams, CancellationToken)"/>
    Task<LedgerListPage> List(
        string customerID,
        LedgerListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows you to create a new ledger entry for a specified customer's
    /// balance. This can be used to increment balance, deduct credits, and change the
    /// expiry date of existing credits.
    ///
    /// <para>## Effects of adding a ledger entry 1. After calling this endpoint, [Fetch
    /// Credit Balance](fetch-customer-credits) will return a credit block that
    /// represents the changes (i.e. balance changes or transfers). 2. A ledger entry
    /// will be added to the credits ledger for this customer, and therefore returned in
    /// the   [View Credits Ledger](fetch-customer-credits-ledger) response as well as
    /// serialized in the response to this request. In   the case of deductions without
    /// a specified block, multiple ledger entries may be created if the deduction spans
    ///
    /// credit blocks. 3. If `invoice_settings` is specified, an invoice will be created
    /// that reflects the cost of the credits (based on   `amount` and
    /// `per_unit_cost_basis`).</para>
    ///
    /// <para>## Currency `currency` sets which currency or custom pricing unit ledger
    /// the entry applies to. It is optional: if it is omitted, Orb uses the customer's
    /// default ledger pricing unit, which may not be the one you intend. We recommend
    /// passing `currency` explicitly on every ledger entry.</para>
    ///
    /// <para>For entries that act on an existing block (`void`, `amendment`, and
    /// `expiration_change`), `currency` must match the block's pricing unit. Otherwise
    /// the request fails with a currency mismatch error.</para>
    ///
    /// <para>## Adding credits   Adding credits is done by creating an entry of type
    /// `increment`. This requires the caller to specify a number of   credits as well
    /// as an optional expiry date in `YYYY-MM-DD` format. Orb also recommends
    /// specifying a description   to assist with auditing. When adding credits, the
    /// caller can also specify a cost basis per-credit, to indicate   how much in USD a
    /// customer paid for a single credit in a block. This can later be used for revenue
    /// recognition.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to increment
    /// credits which will expire in January of 2022.</para>
    ///
    /// <para>```json {   "entry_type": "increment",   "amount": 100,   "expiry_date":
    /// "2022-12-28",   "per_unit_cost_basis": "0.20",   "description": "Purchased 100
    /// credits" } ```</para>
    ///
    /// <para>Note that an `increment` entry always creates a new credit block (defined
    /// by the optional `effective_date` and `expiry_date`); it never modifies an
    /// existing block.</para>
    ///
    /// <para>### Invoicing for credits By default, Orb manipulates the credit ledger
    /// but does not charge for credits. However, if you pass `invoice_settings` in the
    /// body of this request, Orb will also generate a one-off invoice for the customer
    /// for the credits pre-purchase. Note that you _must_ provide the
    /// `per_unit_cost_basis`, since the total charges on the invoice are calculated by
    /// multiplying the cost basis with the number of credit units added. If you invoice
    /// or handle payment of credits outside of Orb (i.e. marketplace customers), set
    /// `mark_as_paid` in the `invoice_settings` to `true` to prevent duplicate
    /// invoicing effects. * if `per_unit_cost_basis` is greater than zero, an invoice
    /// will be generated and `invoice_settings` must be included * if
    /// `invoice_settings` is passed, one of either `custom_due_date` or `net_terms` is
    /// required to determine the due date</para>
    ///
    /// <para>## Deducting Credits Orb allows you to deduct credits from a customer by
    /// creating an entry of type `decrement`. A `decrement` entry records credits as
    /// usage and immediately recognizes revenue at the block's `per_unit_cost_basis`.</para>
    ///
    /// <para>For most credit removals, use `void` (no revenue impact) or
    /// `expiration_change` (revenue recognized on expiration) instead. Only use
    /// `decrement` when credits were genuinely consumed outside of normal event
    /// ingestion.</para>
    ///
    /// <para>Orb matches the algorithm for automatic deductions for determining which
    /// credit blocks to decrement from. In the case that the deduction leads to
    /// multiple ledger entries, the response from this endpoint will be the final
    /// deduction. Orb also optionally allows specifying a description to assist with
    /// auditing.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to decrement
    /// credits.</para>
    ///
    /// <para>```json {   "entry_type": "decrement",   "amount": 20,   "description":
    /// "Removing excess credits" } ```</para>
    ///
    /// <para>## Changing credits expiry If you'd like to change when existing credits
    /// expire, you should create a ledger entry of type `expiration_change`. For this
    /// entry, the required parameter `expiry_date` identifies the _originating_ block,
    /// and the required parameter `target_expiry_date` identifies when the transferred
    /// credits should now expire. A new credit block will be created with expiry date
    /// `target_expiry_date`, with the same cost basis data as the original credit
    /// block, if present.</para>
    ///
    /// <para>Note that the balance of the block with the given `expiry_date` must be at
    /// least equal to the desired transfer amount determined by the `amount` parameter.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to extend the
    /// expiration date of credits by one year:</para>
    ///
    /// <para>```json {   "entry_type": "expiration_change",   "amount": 10,
    /// "expiry_date": "2022-12-28",   "block_id": "UiUhFWeLHPrBY4Ad",
    /// "target_expiry_date": "2023-12-28",   "description": "Extending credit validity"
    /// } ```</para>
    ///
    /// <para>## Voiding credits</para>
    ///
    /// <para>If you'd like to void a credit block, create a ledger entry of type
    /// `void`. For this entry, `block_id` is required to identify the block, and
    /// `amount` indicates how many credits to void, up to the block's initial balance.
    /// Pass in a `void_reason` of `refund` if the void is due to a refund.</para>
    ///
    /// <para>Pass `currency` set to the block's currency or custom pricing unit. If it
    /// is omitted and the block is not in the customer's default ledger pricing unit,
    /// the request fails with a currency mismatch error.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to void 50 credits
    /// from a block that uses a custom pricing unit named `tokens`:</para>
    ///
    /// <para>```json {   "entry_type": "void",   "block_id": "UiUhFWeLHPrBY4Ad",
    /// "amount": 50,   "currency": "tokens",   "void_reason": "refund" } ```</para>
    ///
    /// <para>## Amendment</para>
    ///
    /// <para>If you'd like to undo a decrement on a credit block, create a ledger entry
    /// of type `amendment`. For this entry, `block_id` is required to identify the
    /// block that was originally decremented from, and `amount` indicates how many
    /// credits to return to the customer, up to the block's initial balance.</para>
    /// </summary>
    Task<LedgerCreateEntryResponse> CreateEntry(
        LedgerCreateEntryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateEntry(LedgerCreateEntryParams, CancellationToken)"/>
    Task<LedgerCreateEntryResponse> CreateEntry(
        string customerID,
        LedgerCreateEntryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows you to create a new ledger entry for a specified customer's
    /// balance. This can be used to increment balance, deduct credits, and change the
    /// expiry date of existing credits.
    ///
    /// <para>## Effects of adding a ledger entry 1. After calling this endpoint, [Fetch
    /// Credit Balance](fetch-customer-credits) will return a credit block that
    /// represents the changes (i.e. balance changes or transfers). 2. A ledger entry
    /// will be added to the credits ledger for this customer, and therefore returned in
    /// the   [View Credits Ledger](fetch-customer-credits-ledger) response as well as
    /// serialized in the response to this request. In   the case of deductions without
    /// a specified block, multiple ledger entries may be created if the deduction spans
    ///
    /// credit blocks. 3. If `invoice_settings` is specified, an invoice will be created
    /// that reflects the cost of the credits (based on   `amount` and
    /// `per_unit_cost_basis`).</para>
    ///
    /// <para>## Currency `currency` sets which currency or custom pricing unit ledger
    /// the entry applies to. It is optional: if it is omitted, Orb uses the customer's
    /// default ledger pricing unit, which may not be the one you intend. We recommend
    /// passing `currency` explicitly on every ledger entry.</para>
    ///
    /// <para>For entries that act on an existing block (`void`, `amendment`, and
    /// `expiration_change`), `currency` must match the block's pricing unit. Otherwise
    /// the request fails with a currency mismatch error.</para>
    ///
    /// <para>## Adding credits   Adding credits is done by creating an entry of type
    /// `increment`. This requires the caller to specify a number of   credits as well
    /// as an optional expiry date in `YYYY-MM-DD` format. Orb also recommends
    /// specifying a description   to assist with auditing. When adding credits, the
    /// caller can also specify a cost basis per-credit, to indicate   how much in USD a
    /// customer paid for a single credit in a block. This can later be used for revenue
    /// recognition.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to increment
    /// credits which will expire in January of 2022.</para>
    ///
    /// <para>```json {   "entry_type": "increment",   "amount": 100,   "expiry_date":
    /// "2022-12-28",   "per_unit_cost_basis": "0.20",   "description": "Purchased 100
    /// credits" } ```</para>
    ///
    /// <para>Note that an `increment` entry always creates a new credit block (defined
    /// by the optional `effective_date` and `expiry_date`); it never modifies an
    /// existing block.</para>
    ///
    /// <para>### Invoicing for credits By default, Orb manipulates the credit ledger
    /// but does not charge for credits. However, if you pass `invoice_settings` in the
    /// body of this request, Orb will also generate a one-off invoice for the customer
    /// for the credits pre-purchase. Note that you _must_ provide the
    /// `per_unit_cost_basis`, since the total charges on the invoice are calculated by
    /// multiplying the cost basis with the number of credit units added. If you invoice
    /// or handle payment of credits outside of Orb (i.e. marketplace customers), set
    /// `mark_as_paid` in the `invoice_settings` to `true` to prevent duplicate
    /// invoicing effects. * if `per_unit_cost_basis` is greater than zero, an invoice
    /// will be generated and `invoice_settings` must be included * if
    /// `invoice_settings` is passed, one of either `custom_due_date` or `net_terms` is
    /// required to determine the due date</para>
    ///
    /// <para>## Deducting Credits Orb allows you to deduct credits from a customer by
    /// creating an entry of type `decrement`. A `decrement` entry records credits as
    /// usage and immediately recognizes revenue at the block's `per_unit_cost_basis`.</para>
    ///
    /// <para>For most credit removals, use `void` (no revenue impact) or
    /// `expiration_change` (revenue recognized on expiration) instead. Only use
    /// `decrement` when credits were genuinely consumed outside of normal event
    /// ingestion.</para>
    ///
    /// <para>Orb matches the algorithm for automatic deductions for determining which
    /// credit blocks to decrement from. In the case that the deduction leads to
    /// multiple ledger entries, the response from this endpoint will be the final
    /// deduction. Orb also optionally allows specifying a description to assist with
    /// auditing.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to decrement
    /// credits.</para>
    ///
    /// <para>```json {   "entry_type": "decrement",   "amount": 20,   "description":
    /// "Removing excess credits" } ```</para>
    ///
    /// <para>## Changing credits expiry If you'd like to change when existing credits
    /// expire, you should create a ledger entry of type `expiration_change`. For this
    /// entry, the required parameter `expiry_date` identifies the _originating_ block,
    /// and the required parameter `target_expiry_date` identifies when the transferred
    /// credits should now expire. A new credit block will be created with expiry date
    /// `target_expiry_date`, with the same cost basis data as the original credit
    /// block, if present.</para>
    ///
    /// <para>Note that the balance of the block with the given `expiry_date` must be at
    /// least equal to the desired transfer amount determined by the `amount` parameter.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to extend the
    /// expiration date of credits by one year:</para>
    ///
    /// <para>```json {   "entry_type": "expiration_change",   "amount": 10,
    /// "expiry_date": "2022-12-28",   "block_id": "UiUhFWeLHPrBY4Ad",
    /// "target_expiry_date": "2023-12-28",   "description": "Extending credit validity"
    /// } ```</para>
    ///
    /// <para>## Voiding credits</para>
    ///
    /// <para>If you'd like to void a credit block, create a ledger entry of type
    /// `void`. For this entry, `block_id` is required to identify the block, and
    /// `amount` indicates how many credits to void, up to the block's initial balance.
    /// Pass in a `void_reason` of `refund` if the void is due to a refund.</para>
    ///
    /// <para>Pass `currency` set to the block's currency or custom pricing unit. If it
    /// is omitted and the block is not in the customer's default ledger pricing unit,
    /// the request fails with a currency mismatch error.</para>
    ///
    /// <para>The following snippet illustrates a sample request body to void 50 credits
    /// from a block that uses a custom pricing unit named `tokens`:</para>
    ///
    /// <para>```json {   "entry_type": "void",   "block_id": "UiUhFWeLHPrBY4Ad",
    /// "amount": 50,   "currency": "tokens",   "void_reason": "refund" } ```</para>
    ///
    /// <para>## Amendment</para>
    ///
    /// <para>If you'd like to undo a decrement on a credit block, create a ledger entry
    /// of type `amendment`. For this entry, `block_id` is required to identify the
    /// block that was originally decremented from, and `amount` indicates how many
    /// credits to return to the customer, up to the block's initial balance.</para>
    /// </summary>
    Task<LedgerCreateEntryByExternalIDResponse> CreateEntryByExternalID(
        LedgerCreateEntryByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateEntryByExternalID(LedgerCreateEntryByExternalIDParams, CancellationToken)"/>
    Task<LedgerCreateEntryByExternalIDResponse> CreateEntryByExternalID(
        string externalCustomerID,
        LedgerCreateEntryByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// The credits ledger provides _auditing_ functionality over Orb's credits system
    /// with a list of actions that have taken place to modify a customer's credit
    /// balance. This [paginated endpoint](/api-reference/pagination) lists these
    /// entries, starting from the most recent ledger entry.
    ///
    /// <para>More details on using Orb's real-time credit feature are
    /// [here](/product-catalog/prepurchase).</para>
    ///
    /// <para>There are four major types of modifications to credit balance, detailed
    /// below.</para>
    ///
    /// <para>## Increment Credits (which optionally expire on a future date) can be
    /// added via the API ([Add Ledger Entry](create-ledger-entry)). The ledger entry
    /// for such an action will always contain the total eligible starting and ending
    /// balance for the customer at the time the entry was added to the ledger.</para>
    ///
    /// <para>## Decrement Deductions can occur as a result of an API call to create a
    /// ledger entry (see [Add Ledger Entry](create-ledger-entry)), or automatically as
    /// a result of incurring usage. Both ledger entries present the `decrement` entry
    /// type.</para>
    ///
    /// <para>As usage for a customer is reported into Orb, credits may be deducted
    /// according to the customer's plan configuration. An automated deduction of this
    /// type will result in a ledger entry, also with a starting and ending balance.
    /// Each day's usage for a particular price, invoice, and block will be grouped into
    /// a single entry.</para>
    ///
    /// <para>By default, Orb uses an algorithm that automatically deducts from the
    /// *soonest expiring credit block* first in order to ensure that all credits are
    /// utilized appropriately. As an example, if trial credits with an expiration date
    /// of 2 weeks from now are present for a customer, they will be used before any
    /// deductions take place from a non-expiring credit block.</para>
    ///
    /// <para>If there are multiple blocks with the same expiration date, Orb will
    /// deduct from the block with the *lower cost basis* first (e.g. trial credits with
    /// a \$0 cost basis before paid credits with a \$5.00 cost basis).</para>
    ///
    /// <para>It's also possible for a single usage event's deduction to _span_ credit
    /// blocks. In this case, Orb will deduct from the next block, ending at the credit
    /// block which consists of unexpiring credits. Each of these deductions will lead
    /// to a _separate_ ledger entry, one per credit block that is deducted from. By
    /// default, the customer's total credit balance in Orb can be negative as a result
    /// of a decrement.</para>
    ///
    /// <para>## Expiration change The expiry of credits can be changed as a result of
    /// the API (See [Add Ledger Entry](create-ledger-entry)). This will create a ledger
    /// entry that specifies the balance as well as the initial and target expiry dates.</para>
    ///
    /// <para>Note that for this entry type, `starting_balance` will equal
    /// `ending_balance`, and the `amount` represents the balance transferred. The
    /// credit block linked to the ledger entry is the source credit block from which
    /// there was an expiration change.</para>
    ///
    /// <para>## Credits expiry When a set of credits expire on pre-set expiration date,
    /// the customer's balance automatically reflects this change and adds an entry to
    /// the ledger indicating this event. Note that credit expiry should always happen
    /// close to a date boundary in the customer's timezone.</para>
    ///
    /// <para>## Void initiated Credit blocks can be voided via the API. The `amount` on
    /// this entry corresponds to the number of credits that were remaining in the block
    /// at time of void. `void_reason` will be populated if the void is created with a
    /// reason.</para>
    ///
    /// <para>## Void When a set of credits is voided, the customer's balance
    /// automatically reflects this change and adds an entry to the ledger indicating
    /// this event.</para>
    ///
    /// <para>## Amendment When credits are added to a customer's balance as a result of
    /// a correction, this entry will be added to the ledger to indicate the adjustment
    /// of credits.</para>
    /// </summary>
    Task<LedgerListByExternalIDPage> ListByExternalID(
        LedgerListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListByExternalID(LedgerListByExternalIDParams, CancellationToken)"/>
    Task<LedgerListByExternalIDPage> ListByExternalID(
        string externalCustomerID,
        LedgerListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ILedgerService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ILedgerServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ILedgerServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/{customer_id}/credits/ledger</c>, but is otherwise the
    /// same as <see cref="ILedgerService.List(LedgerListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<LedgerListPage>> List(
        LedgerListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(LedgerListParams, CancellationToken)"/>
    Task<HttpResponse<LedgerListPage>> List(
        string customerID,
        LedgerListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/{customer_id}/credits/ledger_entry</c>, but is otherwise the
    /// same as <see cref="ILedgerService.CreateEntry(LedgerCreateEntryParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<LedgerCreateEntryResponse>> CreateEntry(
        LedgerCreateEntryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateEntry(LedgerCreateEntryParams, CancellationToken)"/>
    Task<HttpResponse<LedgerCreateEntryResponse>> CreateEntry(
        string customerID,
        LedgerCreateEntryParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /customers/external_customer_id/{external_customer_id}/credits/ledger_entry</c>, but is otherwise the
    /// same as <see cref="ILedgerService.CreateEntryByExternalID(LedgerCreateEntryByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<LedgerCreateEntryByExternalIDResponse>> CreateEntryByExternalID(
        LedgerCreateEntryByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="CreateEntryByExternalID(LedgerCreateEntryByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<LedgerCreateEntryByExternalIDResponse>> CreateEntryByExternalID(
        string externalCustomerID,
        LedgerCreateEntryByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /customers/external_customer_id/{external_customer_id}/credits/ledger</c>, but is otherwise the
    /// same as <see cref="ILedgerService.ListByExternalID(LedgerListByExternalIDParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<LedgerListByExternalIDPage>> ListByExternalID(
        LedgerListByExternalIDParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListByExternalID(LedgerListByExternalIDParams, CancellationToken)"/>
    Task<HttpResponse<LedgerListByExternalIDPage>> ListByExternalID(
        string externalCustomerID,
        LedgerListByExternalIDParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
