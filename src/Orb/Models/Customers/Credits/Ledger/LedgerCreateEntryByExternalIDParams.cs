using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.Credits.Ledger;

/// <summary>
/// This endpoint allows you to create a new ledger entry for a specified customer's
/// balance. This can be used to increment balance, deduct credits, and change the
/// expiry date of existing credits.
///
/// <para>## Effects of adding a ledger entry 1. After calling this endpoint, [Fetch
/// Credit Balance](fetch-customer-credits) will return a credit block that   represents
/// the changes (i.e. balance changes or transfers). 2. A ledger entry will be added
/// to the credits ledger for this customer, and therefore returned in the   [View
/// Credits Ledger](fetch-customer-credits-ledger) response as well as serialized
/// in the response to this request. In   the case of deductions without a specified
/// block, multiple ledger entries may be created if the deduction spans   credit
/// blocks. 3. If `invoice_settings` is specified, an invoice will be created that
/// reflects the cost of the credits (based on   `amount` and `per_unit_cost_basis`).</para>
///
/// <para>## Currency `currency` sets which currency or custom pricing unit ledger
/// the entry applies to. It is optional: if it is omitted, Orb uses the customer's
/// default ledger pricing unit, which may not be the one you intend. We recommend
/// passing `currency` explicitly on every ledger entry.</para>
///
/// <para>For entries that act on an existing block (`void`, `amendment`, and `expiration_change`),
/// `currency` must match the block's pricing unit. Otherwise the request fails with
/// a currency mismatch error.</para>
///
/// <para>## Adding credits   Adding credits is done by creating an entry of type
/// `increment`. This requires the caller to specify a number of   credits as well
/// as an optional expiry date in `YYYY-MM-DD` format. Orb also recommends specifying
/// a description   to assist with auditing. When adding credits, the caller can
/// also specify a cost basis per-credit, to indicate   how much in USD a customer
/// paid for a single credit in a block. This can later be used for revenue recognition.</para>
///
/// <para>The following snippet illustrates a sample request body to increment credits
/// which will expire in January of 2022.</para>
///
/// <para>```json {   "entry_type": "increment",   "amount": 100,   "expiry_date":
/// "2022-12-28",   "per_unit_cost_basis": "0.20",   "description": "Purchased 100
/// credits" } ```</para>
///
/// <para>Note that an `increment` entry always creates a new credit block (defined
/// by the optional `effective_date` and `expiry_date`); it never modifies an existing block.</para>
///
/// <para>### Invoicing for credits By default, Orb manipulates the credit ledger
/// but does not charge for credits. However, if you pass `invoice_settings` in the
/// body of this request, Orb will also generate a one-off invoice for the customer
/// for the credits pre-purchase. Note that you _must_ provide the `per_unit_cost_basis`,
/// since the total charges on the invoice are calculated by multiplying the cost
/// basis with the number of credit units added. If you invoice or handle payment
/// of credits outside of Orb (i.e. marketplace customers), set `mark_as_paid` in
/// the `invoice_settings` to `true` to prevent duplicate invoicing effects. * if
/// `per_unit_cost_basis` is greater than zero, an invoice will be generated and `invoice_settings`
/// must be included * if `invoice_settings` is passed, one of either `custom_due_date`
/// or `net_terms` is required to determine the due date</para>
///
/// <para>## Deducting Credits Orb allows you to deduct credits from a customer by
/// creating an entry of type `decrement`. A `decrement` entry records credits as
/// usage and immediately recognizes revenue at the block's `per_unit_cost_basis`.</para>
///
/// <para>For most credit removals, use `void` (no revenue impact) or `expiration_change`
/// (revenue recognized on expiration) instead. Only use `decrement` when credits
/// were genuinely consumed outside of normal event ingestion.</para>
///
/// <para>Orb matches the algorithm for automatic deductions for determining which
/// credit blocks to decrement from. In the case that the deduction leads to multiple
/// ledger entries, the response from this endpoint will be the final deduction.
/// Orb also optionally allows specifying a description to assist with auditing.</para>
///
/// <para>The following snippet illustrates a sample request body to decrement credits.</para>
///
/// <para>```json {   "entry_type": "decrement",   "amount": 20,   "description":
/// "Removing excess credits" } ```</para>
///
/// <para>## Changing credits expiry If you'd like to change when existing credits
/// expire, you should create a ledger entry of type `expiration_change`. For this
/// entry, the required parameter `expiry_date` identifies the _originating_ block,
/// and the required parameter `target_expiry_date` identifies when the transferred
/// credits should now expire. A new credit block will be created with expiry date
/// `target_expiry_date`, with the same cost basis data as the original credit block,
/// if present.</para>
///
/// <para>Note that the balance of the block with the given `expiry_date` must be
/// at least equal to the desired transfer amount determined by the `amount` parameter.</para>
///
/// <para>The following snippet illustrates a sample request body to extend the expiration
/// date of credits by one year:</para>
///
/// <para>```json {   "entry_type": "expiration_change",   "amount": 10,   "expiry_date":
/// "2022-12-28",   "block_id": "UiUhFWeLHPrBY4Ad",   "target_expiry_date": "2023-12-28",
///   "description": "Extending credit validity" } ```</para>
///
/// <para>## Voiding credits</para>
///
/// <para>If you'd like to void a credit block, create a ledger entry of type `void`.
/// For this entry, `block_id` is required to identify the block, and `amount` indicates
/// how many credits to void, up to the block's initial balance. Pass in a `void_reason`
/// of `refund` if the void is due to a refund.</para>
///
/// <para>Pass `currency` set to the block's currency or custom pricing unit. If
/// it is omitted and the block is not in the customer's default ledger pricing unit,
/// the request fails with a currency mismatch error.</para>
///
/// <para>The following snippet illustrates a sample request body to void 50 credits
/// from a block that uses a custom pricing unit named `tokens`:</para>
///
/// <para>```json {   "entry_type": "void",   "block_id": "UiUhFWeLHPrBY4Ad",   "amount":
/// 50,   "currency": "tokens",   "void_reason": "refund" } ```</para>
///
/// <para>## Amendment</para>
///
/// <para>If you'd like to undo a decrement on a credit block, create a ledger entry
/// of type `amendment`. For this entry, `block_id` is required to identify the block
/// that was originally decremented from, and `amount` indicates how many credits
/// to return to the customer, up to the block's initial balance.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class LedgerCreateEntryByExternalIDParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    public string? ExternalCustomerID { get; init; }

    public required LedgerCreateEntryByExternalIDParamsBody Body
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClass<LedgerCreateEntryByExternalIDParamsBody>(
                this.RawBodyData,
                "RawBodyData"
            );
        }
        init { this.RawBodyData = JsonSerializer.SerializeToElement(value); }
    }

    public LedgerCreateEntryByExternalIDParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParams(
        LedgerCreateEntryByExternalIDParams ledgerCreateEntryByExternalIDParams
    )
        : base(ledgerCreateEntryByExternalIDParams)
    {
        this.ExternalCustomerID = ledgerCreateEntryByExternalIDParams.ExternalCustomerID;

        this.RawBodyData = ledgerCreateEntryByExternalIDParams.RawBodyData;
    }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string externalCustomerID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
        this.ExternalCustomerID = externalCustomerID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string externalCustomerID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            rawBodyData,
            externalCustomerID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ExternalCustomerID"] = JsonSerializer.SerializeToElement(
                        this.ExternalCustomerID
                    ),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this.RawBodyData),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(LedgerCreateEntryByExternalIDParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.ExternalCustomerID?.Equals(other.ExternalCustomerID)
                ?? other.ExternalCustomerID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this.RawBodyData.Equals(other.RawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/customers/external_customer_id/{0}/credits/ledger_entry",
                    ParamsBase.EscapePathParam(this.ExternalCustomerID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

[JsonConverter(typeof(LedgerCreateEntryByExternalIDParamsBodyConverter))]
public record class LedgerCreateEntryByExternalIDParamsBody : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public double? Amount
    {
        get
        {
            return Match<double?>(
                increment: (x) => x.Amount,
                decrement: (x) => x.Amount,
                expirationChange: (x) => x.Amount,
                void_: (x) => x.Amount,
                amendment: (x) => x.Amount
            );
        }
    }

    public JsonElement EntryType
    {
        get
        {
            return Match(
                increment: (x) => x.EntryType,
                decrement: (x) => x.EntryType,
                expirationChange: (x) => x.EntryType,
                void_: (x) => x.EntryType,
                amendment: (x) => x.EntryType
            );
        }
    }

    public string? Currency
    {
        get
        {
            return Match<string?>(
                increment: (x) => x.Currency,
                decrement: (x) => x.Currency,
                expirationChange: (x) => x.Currency,
                void_: (x) => x.Currency,
                amendment: (x) => x.Currency
            );
        }
    }

    public string? Description
    {
        get
        {
            return Match<string?>(
                increment: (x) => x.Description,
                decrement: (x) => x.Description,
                expirationChange: (x) => x.Description,
                void_: (x) => x.Description,
                amendment: (x) => x.Description
            );
        }
    }

    public System::DateTimeOffset? ExpiryDate
    {
        get
        {
            return Match<System::DateTimeOffset?>(
                increment: (x) => x.ExpiryDate,
                decrement: (_) => null,
                expirationChange: (x) => x.ExpiryDate,
                void_: (_) => null,
                amendment: (_) => null
            );
        }
    }

    public string? BlockID
    {
        get
        {
            return Match<string?>(
                increment: (_) => null,
                decrement: (_) => null,
                expirationChange: (x) => x.BlockID,
                void_: (x) => x.BlockID,
                amendment: (x) => x.BlockID
            );
        }
    }

    public LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyIncrement value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyDecrement value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyExpirationChange value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyVoid value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyAmendment value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBody(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LedgerCreateEntryByExternalIDParamsBodyIncrement"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickIncrement(out var value)) {
    ///     // `value` is of type `LedgerCreateEntryByExternalIDParamsBodyIncrement`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickIncrement(
        [NotNullWhen(true)] out LedgerCreateEntryByExternalIDParamsBodyIncrement? value
    )
    {
        value = this.Value as LedgerCreateEntryByExternalIDParamsBodyIncrement;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LedgerCreateEntryByExternalIDParamsBodyDecrement"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDecrement(out var value)) {
    ///     // `value` is of type `LedgerCreateEntryByExternalIDParamsBodyDecrement`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDecrement(
        [NotNullWhen(true)] out LedgerCreateEntryByExternalIDParamsBodyDecrement? value
    )
    {
        value = this.Value as LedgerCreateEntryByExternalIDParamsBodyDecrement;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LedgerCreateEntryByExternalIDParamsBodyExpirationChange"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickExpirationChange(out var value)) {
    ///     // `value` is of type `LedgerCreateEntryByExternalIDParamsBodyExpirationChange`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickExpirationChange(
        [NotNullWhen(true)] out LedgerCreateEntryByExternalIDParamsBodyExpirationChange? value
    )
    {
        value = this.Value as LedgerCreateEntryByExternalIDParamsBodyExpirationChange;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LedgerCreateEntryByExternalIDParamsBodyVoid"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickVoid(out var value)) {
    ///     // `value` is of type `LedgerCreateEntryByExternalIDParamsBodyVoid`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickVoid(
        [NotNullWhen(true)] out LedgerCreateEntryByExternalIDParamsBodyVoid? value
    )
    {
        value = this.Value as LedgerCreateEntryByExternalIDParamsBodyVoid;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LedgerCreateEntryByExternalIDParamsBodyAmendment"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAmendment(out var value)) {
    ///     // `value` is of type `LedgerCreateEntryByExternalIDParamsBodyAmendment`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAmendment(
        [NotNullWhen(true)] out LedgerCreateEntryByExternalIDParamsBodyAmendment? value
    )
    {
        value = this.Value as LedgerCreateEntryByExternalIDParamsBodyAmendment;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (LedgerCreateEntryByExternalIDParamsBodyIncrement value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyDecrement value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyExpirationChange value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyVoid value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyAmendment value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<LedgerCreateEntryByExternalIDParamsBodyIncrement> increment,
        System::Action<LedgerCreateEntryByExternalIDParamsBodyDecrement> decrement,
        System::Action<LedgerCreateEntryByExternalIDParamsBodyExpirationChange> expirationChange,
        System::Action<LedgerCreateEntryByExternalIDParamsBodyVoid> void_,
        System::Action<LedgerCreateEntryByExternalIDParamsBodyAmendment> amendment
    )
    {
        switch (this.Value)
        {
            case LedgerCreateEntryByExternalIDParamsBodyIncrement value:
                increment(value);
                break;
            case LedgerCreateEntryByExternalIDParamsBodyDecrement value:
                decrement(value);
                break;
            case LedgerCreateEntryByExternalIDParamsBodyExpirationChange value:
                expirationChange(value);
                break;
            case LedgerCreateEntryByExternalIDParamsBodyVoid value:
                void_(value);
                break;
            case LedgerCreateEntryByExternalIDParamsBodyAmendment value:
                amendment(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBody"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (LedgerCreateEntryByExternalIDParamsBodyIncrement value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyDecrement value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyExpirationChange value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyVoid value) =&gt; {...},
    ///     (LedgerCreateEntryByExternalIDParamsBodyAmendment value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<LedgerCreateEntryByExternalIDParamsBodyIncrement, T> increment,
        System::Func<LedgerCreateEntryByExternalIDParamsBodyDecrement, T> decrement,
        System::Func<LedgerCreateEntryByExternalIDParamsBodyExpirationChange, T> expirationChange,
        System::Func<LedgerCreateEntryByExternalIDParamsBodyVoid, T> void_,
        System::Func<LedgerCreateEntryByExternalIDParamsBodyAmendment, T> amendment
    )
    {
        return this.Value switch
        {
            LedgerCreateEntryByExternalIDParamsBodyIncrement value => increment(value),
            LedgerCreateEntryByExternalIDParamsBodyDecrement value => decrement(value),
            LedgerCreateEntryByExternalIDParamsBodyExpirationChange value => expirationChange(
                value
            ),
            LedgerCreateEntryByExternalIDParamsBodyVoid value => void_(value),
            LedgerCreateEntryByExternalIDParamsBodyAmendment value => amendment(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBody"
            ),
        };
    }

    public static implicit operator LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyIncrement value
    ) => new(value);

    public static implicit operator LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyDecrement value
    ) => new(value);

    public static implicit operator LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyExpirationChange value
    ) => new(value);

    public static implicit operator LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyVoid value
    ) => new(value);

    public static implicit operator LedgerCreateEntryByExternalIDParamsBody(
        LedgerCreateEntryByExternalIDParamsBodyAmendment value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException(
                "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBody"
            );
        }
        this.Switch(
            (increment) => increment.Validate(),
            (decrement) => decrement.Validate(),
            (expirationChange) => expirationChange.Validate(),
            (void_) => void_.Validate(),
            (amendment) => amendment.Validate()
        );
    }

    public virtual bool Equals(LedgerCreateEntryByExternalIDParamsBody? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            LedgerCreateEntryByExternalIDParamsBodyIncrement _ => 0,
            LedgerCreateEntryByExternalIDParamsBodyDecrement _ => 1,
            LedgerCreateEntryByExternalIDParamsBodyExpirationChange _ => 2,
            LedgerCreateEntryByExternalIDParamsBodyVoid _ => 3,
            LedgerCreateEntryByExternalIDParamsBodyAmendment _ => 4,
            _ => -1,
        };
    }
}

sealed class LedgerCreateEntryByExternalIDParamsBodyConverter
    : JsonConverter<LedgerCreateEntryByExternalIDParamsBody>
{
    public override LedgerCreateEntryByExternalIDParamsBody? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? entryType;
        try
        {
            entryType = element.GetProperty("entry_type").GetString();
        }
        catch
        {
            entryType = null;
        }

        switch (entryType)
        {
            case "increment":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LedgerCreateEntryByExternalIDParamsBodyIncrement>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "decrement":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LedgerCreateEntryByExternalIDParamsBodyDecrement>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "expiration_change":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LedgerCreateEntryByExternalIDParamsBodyExpirationChange>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "void":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LedgerCreateEntryByExternalIDParamsBodyVoid>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "amendment":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<LedgerCreateEntryByExternalIDParamsBodyAmendment>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new LedgerCreateEntryByExternalIDParamsBody(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerCreateEntryByExternalIDParamsBody value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyIncrement,
        LedgerCreateEntryByExternalIDParamsBodyIncrementFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyIncrement : JsonModel
{
    /// <summary>
    /// The number of credits to effect. Note that this is required for increment,
    /// decrement, void, or undo operations.
    /// </summary>
    public required double Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    public JsonElement EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("entry_type");
        }
        init { this._rawData.Set("entry_type", value); }
    }

    /// <summary>
    /// The currency or custom pricing unit to use for this ledger entry. If this
    /// is a real-world currency, it must match the customer's invoicing currency.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Optional metadata that can be specified when adding ledger results via the
    /// API. For example, this can be used to note an increment refers to trial credits,
    /// or for noting corrections as a result of an incident, etc.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// An ISO 8601 format date that denotes when this credit balance should become
    /// available for use.
    /// </summary>
    public System::DateTimeOffset? EffectiveDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("effective_date");
        }
        init { this._rawData.Set("effective_date", value); }
    }

    /// <summary>
    /// An ISO 8601 format date that denotes when this credit balance should expire.
    /// </summary>
    public System::DateTimeOffset? ExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("expiry_date");
        }
        init { this._rawData.Set("expiry_date", value); }
    }

    /// <summary>
    /// Optional filter to specify which items this credit block applies to. If not
    /// specified, the block will apply to all items for the pricing unit.
    /// </summary>
    public IReadOnlyList<LedgerCreateEntryByExternalIDParamsBodyIncrementFilter>? Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<LedgerCreateEntryByExternalIDParamsBodyIncrementFilter>
            >("filters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<LedgerCreateEntryByExternalIDParamsBodyIncrementFilter>?>(
                "filters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Passing `invoice_settings` automatically generates an invoice for the newly
    /// added credits. If `invoice_settings` is passed, you must specify per_unit_cost_basis,
    /// as the calculation of the invoice total is done on that basis.
    /// </summary>
    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings? InvoiceSettings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings>(
                "invoice_settings"
            );
        }
        init { this._rawData.Set("invoice_settings", value); }
    }

    /// <summary>
    /// User-specified key/value pairs for the resource. Individual keys can be removed
    /// by setting the value to `null`, and the entire metadata mapping can be cleared
    /// by setting `metadata` to `null`.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string?>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Can only be specified when entry_type=increment. How much, in the customer's
    /// currency, a customer paid for a single credit in this block
    /// </summary>
    public string? PerUnitCostBasis
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("per_unit_cost_basis");
        }
        init { this._rawData.Set("per_unit_cost_basis", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        if (!JsonElement.DeepEquals(this.EntryType, JsonSerializer.SerializeToElement("increment")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.Currency;
        _ = this.Description;
        _ = this.EffectiveDate;
        _ = this.ExpiryDate;
        foreach (var item in this.Filters ?? [])
        {
            item.Validate();
        }
        this.InvoiceSettings?.Validate();
        _ = this.Metadata;
        _ = this.PerUnitCostBasis;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrement()
    {
        this.EntryType = JsonSerializer.SerializeToElement("increment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyIncrement(
        LedgerCreateEntryByExternalIDParamsBodyIncrement ledgerCreateEntryByExternalIDParamsBodyIncrement
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyIncrement) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyIncrement(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.EntryType = JsonSerializer.SerializeToElement("increment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyIncrement(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyIncrementFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyIncrement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyIncrement(double amount)
        : this()
    {
        this.Amount = amount;
    }
}

class LedgerCreateEntryByExternalIDParamsBodyIncrementFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyIncrement>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyIncrement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyIncrement.FromRawUnchecked(rawData);
}

/// <summary>
/// A PriceFilter that only allows item_id field for block filters.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilter,
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilterFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyIncrementFilter : JsonModel
{
    /// <summary>
    /// The property of the price the block applies to. Only item_id is supported.
    /// </summary>
    public required ApiEnum<
        string,
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField
    > Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField>
            >("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<
        string,
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator
    > Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator>
            >("operator");
        }
        init { this._rawData.Set("operator", value); }
    }

    /// <summary>
    /// The IDs or values that match this filter.
    /// </summary>
    public required IReadOnlyList<string> Values
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("values");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "values",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Field.Validate();
        this.Operator.Validate();
        _ = this.Values;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyIncrementFilter(
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilter ledgerCreateEntryByExternalIDParamsBodyIncrementFilter
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyIncrementFilter) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyIncrementFilter(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyIncrementFilter(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyIncrementFilterFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyIncrementFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LedgerCreateEntryByExternalIDParamsBodyIncrementFilterFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyIncrementFilter>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyIncrementFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyIncrementFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price the block applies to. Only item_id is supported.
/// </summary>
[JsonConverter(typeof(LedgerCreateEntryByExternalIDParamsBodyIncrementFilterFieldConverter))]
public enum LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField
{
    ItemID,
}

sealed class LedgerCreateEntryByExternalIDParamsBodyIncrementFilterFieldConverter
    : JsonConverter<LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField>
{
    public override LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "item_id" => LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField.ItemID,
            _ => (LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                LedgerCreateEntryByExternalIDParamsBodyIncrementFilterField.ItemID => "item_id",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Should prices that match the filter be included or excluded.
/// </summary>
[JsonConverter(typeof(LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperatorConverter))]
public enum LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator
{
    Includes,
    Excludes,
}

sealed class LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperatorConverter
    : JsonConverter<LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator>
{
    public override LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator.Includes,
            "excludes" => LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator.Excludes,
            _ => (LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator.Includes =>
                    "includes",
                LedgerCreateEntryByExternalIDParamsBodyIncrementFilterOperator.Excludes =>
                    "excludes",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Passing `invoice_settings` automatically generates an invoice for the newly added
/// credits. If `invoice_settings` is passed, you must specify per_unit_cost_basis,
/// as the calculation of the invoice total is done on that basis.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings,
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings
    : JsonModel
{
    /// <summary>
    /// Whether the credits purchase invoice should auto collect with the customer's
    /// saved payment method.
    /// </summary>
    public required bool AutoCollection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("auto_collection");
        }
        init { this._rawData.Set("auto_collection", value); }
    }

    /// <summary>
    /// An optional custom due date for the invoice. If not set, the due date will
    /// be calculated based on the `net_terms` value.
    /// </summary>
    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate? CustomDueDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate>(
                "custom_due_date"
            );
        }
        init { this._rawData.Set("custom_due_date", value); }
    }

    /// <summary>
    /// An ISO 8601 format date that denotes when this invoice should be dated in
    /// the customer's timezone. If not provided, the invoice date will default to
    /// the credit block's effective date.
    /// </summary>
    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate? InvoiceDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate>(
                "invoice_date"
            );
        }
        init { this._rawData.Set("invoice_date", value); }
    }

    /// <summary>
    /// The ID of the Item to be used for the invoice line item. If not provided,
    /// a default 'Credits' item will be used.
    /// </summary>
    public string? ItemID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("item_id");
        }
        init { this._rawData.Set("item_id", value); }
    }

    /// <summary>
    /// If true, the new credits purchase invoice will be marked as paid.
    /// </summary>
    public bool? MarkAsPaid
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("mark_as_paid");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("mark_as_paid", value);
        }
    }

    /// <summary>
    /// An optional memo to display on the invoice.
    /// </summary>
    public string? Memo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("memo");
        }
        init { this._rawData.Set("memo", value); }
    }

    /// <summary>
    /// The number of days until the invoice is due, counting the start date as day
    /// 1, so net 30 from October 1 is due October 30. The account's [due date calculation
    /// method](/invoicing/payments#configuring-net-terms-and-collection-behavior)
    /// sets whether the start date is the invoice date or the issuance date. A value
    /// of '0' here represents that the invoice is due on issue. You must set either
    /// `net_terms` or `custom_due_date`, but not both.
    /// </summary>
    public long? NetTerms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("net_terms");
        }
        init { this._rawData.Set("net_terms", value); }
    }

    /// <summary>
    /// An optional external ID to associate with the payment. Only applicable when
    /// `mark_as_paid` is true.
    /// </summary>
    public string? PaymentExternalID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_external_id");
        }
        init { this._rawData.Set("payment_external_id", value); }
    }

    /// <summary>
    /// If true, the new credit block will require that the corresponding invoice
    /// is paid before it can be drawn down from.
    /// </summary>
    public bool? RequireSuccessfulPayment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("require_successful_payment");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("require_successful_payment", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AutoCollection;
        this.CustomDueDate?.Validate();
        this.InvoiceDate?.Validate();
        _ = this.ItemID;
        _ = this.MarkAsPaid;
        _ = this.Memo;
        _ = this.NetTerms;
        _ = this.PaymentExternalID;
        _ = this.RequireSuccessfulPayment;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings(
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings ledgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings(bool autoCollection)
        : this()
    {
        this.AutoCollection = autoCollection;
    }
}

class LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettings.FromRawUnchecked(rawData);
}

/// <summary>
/// An optional custom due date for the invoice. If not set, the due date will be
/// calculated based on the `net_terms` value.
/// </summary>
[JsonConverter(
    typeof(LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDateConverter)
)]
public record class LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate
    : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate(
        System::DateTimeOffset value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate(
        JsonElement element
    )
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDate(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDate([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="System::DateTimeOffset"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDateTime(out var value)) {
    ///     // `value` is of type `System::DateTimeOffset`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDateTime([NotNullWhen(true)] out System::DateTimeOffset? value)
    {
        value = this.Value as System::DateTimeOffset?;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (string value) =&gt; {...},
    ///     (System::DateTimeOffset value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<string> @date,
        System::Action<System::DateTimeOffset> @dateTime
    )
    {
        switch (this.Value)
        {
            case string value:
                @date(value);
                break;
            case System::DateTimeOffset value:
                @dateTime(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (string value) =&gt; {...},
    ///     (System::DateTimeOffset value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<string, T> @date,
        System::Func<System::DateTimeOffset, T> @dateTime
    )
    {
        return this.Value switch
        {
            string value => @date(value),
            System::DateTimeOffset value => @dateTime(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate"
            ),
        };
    }

    public static implicit operator LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate(
        string value
    ) => new(value);

    public static implicit operator LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate(
        System::DateTimeOffset value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException(
                "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate"
            );
        }
    }

    public virtual bool Equals(
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            string _ => 0,
            System::DateTimeOffset _ => 1,
            _ => -1,
        };
    }
}

sealed class LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDateConverter
    : JsonConverter<LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate?>
{
    public override LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (
                deserialized != null
                && !(deserialized.Contains("T") || deserialized.Contains("t"))
                && !deserialized.Contains(":")
            )
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        try
        {
            if (
                element.ValueKind == JsonValueKind.String
                && element.GetString() is string rawString
                && (rawString.Contains("T") || rawString.Contains("t"))
            )
            {
                return new(
                    JsonSerializer.Deserialize<System::DateTimeOffset>(element, options),
                    element
                );
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsCustomDueDate? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

/// <summary>
/// An ISO 8601 format date that denotes when this invoice should be dated in the
/// customer's timezone. If not provided, the invoice date will default to the credit
/// block's effective date.
/// </summary>
[JsonConverter(
    typeof(LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDateConverter)
)]
public record class LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate
    : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate(
        string value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate(
        System::DateTimeOffset value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate(
        JsonElement element
    )
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDate(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDate([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="System::DateTimeOffset"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDateTime(out var value)) {
    ///     // `value` is of type `System::DateTimeOffset`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDateTime([NotNullWhen(true)] out System::DateTimeOffset? value)
    {
        value = this.Value as System::DateTimeOffset?;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (string value) =&gt; {...},
    ///     (System::DateTimeOffset value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<string> @date,
        System::Action<System::DateTimeOffset> @dateTime
    )
    {
        switch (this.Value)
        {
            case string value:
                @date(value);
                break;
            case System::DateTimeOffset value:
                @dateTime(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (string value) =&gt; {...},
    ///     (System::DateTimeOffset value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<string, T> @date,
        System::Func<System::DateTimeOffset, T> @dateTime
    )
    {
        return this.Value switch
        {
            string value => @date(value),
            System::DateTimeOffset value => @dateTime(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate"
            ),
        };
    }

    public static implicit operator LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate(
        string value
    ) => new(value);

    public static implicit operator LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate(
        System::DateTimeOffset value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException(
                "Data did not match any variant of LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate"
            );
        }
    }

    public virtual bool Equals(
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            string _ => 0,
            System::DateTimeOffset _ => 1,
            _ => -1,
        };
    }
}

sealed class LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDateConverter
    : JsonConverter<LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate?>
{
    public override LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (
                deserialized != null
                && !(deserialized.Contains("T") || deserialized.Contains("t"))
                && !deserialized.Contains(":")
            )
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        try
        {
            if (
                element.ValueKind == JsonValueKind.String
                && element.GetString() is string rawString
                && (rawString.Contains("T") || rawString.Contains("t"))
            )
            {
                return new(
                    JsonSerializer.Deserialize<System::DateTimeOffset>(element, options),
                    element
                );
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerCreateEntryByExternalIDParamsBodyIncrementInvoiceSettingsInvoiceDate? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyDecrement,
        LedgerCreateEntryByExternalIDParamsBodyDecrementFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyDecrement : JsonModel
{
    /// <summary>
    /// The number of credits to effect. Note that this is required for increment,
    /// decrement, void, or undo operations.
    /// </summary>
    public required double Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    public JsonElement EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("entry_type");
        }
        init { this._rawData.Set("entry_type", value); }
    }

    /// <summary>
    /// The currency or custom pricing unit to use for this ledger entry. If this
    /// is a real-world currency, it must match the customer's invoicing currency.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Optional metadata that can be specified when adding ledger results via the
    /// API. For example, this can be used to note an increment refers to trial credits,
    /// or for noting corrections as a result of an incident, etc.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// User-specified key/value pairs for the resource. Individual keys can be removed
    /// by setting the value to `null`, and the entire metadata mapping can be cleared
    /// by setting `metadata` to `null`.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string?>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        if (!JsonElement.DeepEquals(this.EntryType, JsonSerializer.SerializeToElement("decrement")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.Currency;
        _ = this.Description;
        _ = this.Metadata;
    }

    public LedgerCreateEntryByExternalIDParamsBodyDecrement()
    {
        this.EntryType = JsonSerializer.SerializeToElement("decrement");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyDecrement(
        LedgerCreateEntryByExternalIDParamsBodyDecrement ledgerCreateEntryByExternalIDParamsBodyDecrement
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyDecrement) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyDecrement(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.EntryType = JsonSerializer.SerializeToElement("decrement");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyDecrement(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyDecrementFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyDecrement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyDecrement(double amount)
        : this()
    {
        this.Amount = amount;
    }
}

class LedgerCreateEntryByExternalIDParamsBodyDecrementFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyDecrement>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyDecrement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyDecrement.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyExpirationChange,
        LedgerCreateEntryByExternalIDParamsBodyExpirationChangeFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyExpirationChange : JsonModel
{
    public JsonElement EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("entry_type");
        }
        init { this._rawData.Set("entry_type", value); }
    }

    /// <summary>
    /// A date (specified in YYYY-MM-DD format) used for expiration change, denoting
    /// when credits transferred (as part of a partial block expiration) should expire.
    /// This date must be on or after the effective date of the credit block.
    /// </summary>
    public required string TargetExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("target_expiry_date");
        }
        init { this._rawData.Set("target_expiry_date", value); }
    }

    /// <summary>
    /// The number of credits to effect. Note that this is required for increment,
    /// decrement, void, or undo operations.
    /// </summary>
    public double? Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The ID of the block affected by an expiration_change, used to differentiate
    /// between multiple blocks with the same `expiry_date`.
    /// </summary>
    public string? BlockID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("block_id");
        }
        init { this._rawData.Set("block_id", value); }
    }

    /// <summary>
    /// The currency or custom pricing unit to use for this ledger entry. If this
    /// is a real-world currency, it must match the customer's invoicing currency.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Optional metadata that can be specified when adding ledger results via the
    /// API. For example, this can be used to note an increment refers to trial credits,
    /// or for noting corrections as a result of an incident, etc.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// An ISO 8601 format date that identifies the origination credit block to expire
    /// </summary>
    public System::DateTimeOffset? ExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("expiry_date");
        }
        init { this._rawData.Set("expiry_date", value); }
    }

    /// <summary>
    /// User-specified key/value pairs for the resource. Individual keys can be removed
    /// by setting the value to `null`, and the entire metadata mapping can be cleared
    /// by setting `metadata` to `null`.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string?>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.EntryType,
                JsonSerializer.SerializeToElement("expiration_change")
            )
        )
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.TargetExpiryDate;
        _ = this.Amount;
        _ = this.BlockID;
        _ = this.Currency;
        _ = this.Description;
        _ = this.ExpiryDate;
        _ = this.Metadata;
    }

    public LedgerCreateEntryByExternalIDParamsBodyExpirationChange()
    {
        this.EntryType = JsonSerializer.SerializeToElement("expiration_change");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyExpirationChange(
        LedgerCreateEntryByExternalIDParamsBodyExpirationChange ledgerCreateEntryByExternalIDParamsBodyExpirationChange
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyExpirationChange) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyExpirationChange(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.EntryType = JsonSerializer.SerializeToElement("expiration_change");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyExpirationChange(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyExpirationChangeFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyExpirationChange FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyExpirationChange(string targetExpiryDate)
        : this()
    {
        this.TargetExpiryDate = targetExpiryDate;
    }
}

class LedgerCreateEntryByExternalIDParamsBodyExpirationChangeFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyExpirationChange>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyExpirationChange FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyExpirationChange.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyVoid,
        LedgerCreateEntryByExternalIDParamsBodyVoidFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyVoid : JsonModel
{
    /// <summary>
    /// The number of credits to effect. Note that this is required for increment,
    /// decrement, void, or undo operations.
    /// </summary>
    public required double Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The ID of the block to void.
    /// </summary>
    public required string BlockID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("block_id");
        }
        init { this._rawData.Set("block_id", value); }
    }

    public JsonElement EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("entry_type");
        }
        init { this._rawData.Set("entry_type", value); }
    }

    /// <summary>
    /// The currency or custom pricing unit to use for this ledger entry. If this
    /// is a real-world currency, it must match the customer's invoicing currency.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Optional metadata that can be specified when adding ledger results via the
    /// API. For example, this can be used to note an increment refers to trial credits,
    /// or for noting corrections as a result of an incident, etc.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// User-specified key/value pairs for the resource. Individual keys can be removed
    /// by setting the value to `null`, and the entire metadata mapping can be cleared
    /// by setting `metadata` to `null`.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string?>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Can only be specified when `entry_type=void`. The reason for the void.
    /// </summary>
    public ApiEnum<string, LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason>? VoidReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason>
            >("void_reason");
        }
        init { this._rawData.Set("void_reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.BlockID;
        if (!JsonElement.DeepEquals(this.EntryType, JsonSerializer.SerializeToElement("void")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.Currency;
        _ = this.Description;
        _ = this.Metadata;
        this.VoidReason?.Validate();
    }

    public LedgerCreateEntryByExternalIDParamsBodyVoid()
    {
        this.EntryType = JsonSerializer.SerializeToElement("void");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyVoid(
        LedgerCreateEntryByExternalIDParamsBodyVoid ledgerCreateEntryByExternalIDParamsBodyVoid
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyVoid) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyVoid(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.EntryType = JsonSerializer.SerializeToElement("void");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyVoid(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyVoidFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyVoid FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LedgerCreateEntryByExternalIDParamsBodyVoidFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyVoid>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyVoid FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyVoid.FromRawUnchecked(rawData);
}

/// <summary>
/// Can only be specified when `entry_type=void`. The reason for the void.
/// </summary>
[JsonConverter(typeof(LedgerCreateEntryByExternalIDParamsBodyVoidVoidReasonConverter))]
public enum LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason
{
    Refund,
}

sealed class LedgerCreateEntryByExternalIDParamsBodyVoidVoidReasonConverter
    : JsonConverter<LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason>
{
    public override LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "refund" => LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason.Refund,
            _ => (LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                LedgerCreateEntryByExternalIDParamsBodyVoidVoidReason.Refund => "refund",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        LedgerCreateEntryByExternalIDParamsBodyAmendment,
        LedgerCreateEntryByExternalIDParamsBodyAmendmentFromRaw
    >)
)]
public sealed record class LedgerCreateEntryByExternalIDParamsBodyAmendment : JsonModel
{
    /// <summary>
    /// The number of credits to effect. Note that this is required for increment,
    /// decrement or void operations.
    /// </summary>
    public required double Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The ID of the block to reverse a decrement from.
    /// </summary>
    public required string BlockID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("block_id");
        }
        init { this._rawData.Set("block_id", value); }
    }

    public JsonElement EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("entry_type");
        }
        init { this._rawData.Set("entry_type", value); }
    }

    /// <summary>
    /// The currency or custom pricing unit to use for this ledger entry. If this
    /// is a real-world currency, it must match the customer's invoicing currency.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Optional metadata that can be specified when adding ledger results via the
    /// API. For example, this can be used to note an increment refers to trial credits,
    /// or for noting corrections as a result of an incident, etc.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// User-specified key/value pairs for the resource. Individual keys can be removed
    /// by setting the value to `null`, and the entire metadata mapping can be cleared
    /// by setting `metadata` to `null`.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string?>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string?>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.BlockID;
        if (!JsonElement.DeepEquals(this.EntryType, JsonSerializer.SerializeToElement("amendment")))
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.Currency;
        _ = this.Description;
        _ = this.Metadata;
    }

    public LedgerCreateEntryByExternalIDParamsBodyAmendment()
    {
        this.EntryType = JsonSerializer.SerializeToElement("amendment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerCreateEntryByExternalIDParamsBodyAmendment(
        LedgerCreateEntryByExternalIDParamsBodyAmendment ledgerCreateEntryByExternalIDParamsBodyAmendment
    )
        : base(ledgerCreateEntryByExternalIDParamsBodyAmendment) { }
#pragma warning restore CS8618

    public LedgerCreateEntryByExternalIDParamsBodyAmendment(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.EntryType = JsonSerializer.SerializeToElement("amendment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerCreateEntryByExternalIDParamsBodyAmendment(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LedgerCreateEntryByExternalIDParamsBodyAmendmentFromRaw.FromRawUnchecked"/>
    public static LedgerCreateEntryByExternalIDParamsBodyAmendment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LedgerCreateEntryByExternalIDParamsBodyAmendmentFromRaw
    : IFromRawJson<LedgerCreateEntryByExternalIDParamsBodyAmendment>
{
    /// <inheritdoc/>
    public LedgerCreateEntryByExternalIDParamsBodyAmendment FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LedgerCreateEntryByExternalIDParamsBodyAmendment.FromRawUnchecked(rawData);
}
