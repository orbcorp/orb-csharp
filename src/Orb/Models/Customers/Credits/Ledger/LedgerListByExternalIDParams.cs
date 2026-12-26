using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.Credits.Ledger;

/// <summary>
/// The credits ledger provides _auditing_ functionality over Orb's credits system
/// with a list of actions that have taken place to modify a customer's credit balance.
/// This [paginated endpoint](/api-reference/pagination) lists these entries, starting
/// from the most recent ledger entry.
///
/// <para>More details on using Orb's real-time credit feature are [here](/product-catalog/prepurchase).</para>
///
/// <para>There are four major types of modifications to credit balance, detailed below.</para>
///
/// <para>## Increment Credits (which optionally expire on a future date) can be
/// added via the API ([Add Ledger Entry](create-ledger-entry)). The ledger entry
/// for such an action will always contain the total eligible starting and ending
/// balance for the customer at the time the entry was added to the ledger.</para>
///
/// <para>## Decrement Deductions can occur as a result of an API call to create
/// a ledger entry (see [Add Ledger Entry](create-ledger-entry)), or automatically
/// as a result of incurring usage. Both ledger entries present the `decrement` entry type.</para>
///
/// <para>As usage for a customer is reported into Orb, credits may be deducted according
/// to the customer's plan configuration. An automated deduction of this type will
/// result in a ledger entry, also with a starting and ending balance. Each day's
/// usage for a particular price, invoice, and block will be grouped into a single entry.</para>
///
/// <para>By default, Orb uses an algorithm that automatically deducts from the *soonest
/// expiring credit block* first in order to ensure that all credits are utilized
/// appropriately. As an example, if trial credits with an expiration date of 2 weeks
/// from now are present for a customer, they will be used before any deductions take
/// place from a non-expiring credit block.</para>
///
/// <para>If there are multiple blocks with the same expiration date, Orb will deduct
/// from the block with the *lower cost basis* first (e.g. trial credits with a \$0
/// cost basis before paid credits with a \$5.00 cost basis).</para>
///
/// <para>It's also possible for a single usage event's deduction to _span_ credit
/// blocks. In this case, Orb will deduct from the next block, ending at the credit
/// block which consists of unexpiring credits. Each of these deductions will lead
/// to a _separate_ ledger entry, one per credit block that is deducted from. By default,
/// the customer's total credit balance in Orb can be negative as a result of a decrement.</para>
///
/// <para>## Expiration change The expiry of credits can be changed as a result of
/// the API (See [Add Ledger Entry](create-ledger-entry)). This will create a ledger
/// entry that specifies the balance as well as the initial and target expiry dates.</para>
///
/// <para>Note that for this entry type, `starting_balance` will equal `ending_balance`,
/// and the `amount` represents the balance transferred. The credit block linked to
/// the ledger entry is the source credit block from which there was an expiration change.</para>
///
/// <para>## Credits expiry When a set of credits expire on pre-set expiration date,
/// the customer's balance automatically reflects this change and adds an entry to
/// the ledger indicating this event. Note that credit expiry should always happen
/// close to a date boundary in the customer's timezone.</para>
///
/// <para>## Void initiated Credit blocks can be voided via the API. The `amount`
/// on this entry corresponds to the number of credits that were remaining in the
/// block at time of void. `void_reason` will be populated if the void is created
/// with a reason.</para>
///
/// <para>## Void When a set of credits is voided, the customer's balance automatically
/// reflects this change and adds an entry to the ledger indicating this event.</para>
///
/// <para>## Amendment When credits are added to a customer's balance as a result
/// of a correction, this entry will be added to the ledger to indicate the adjustment
/// of credits.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class LedgerListByExternalIDParams : ParamsBase
{
    public string? ExternalCustomerID { get; init; }

    public System::DateTimeOffset? CreatedAtGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>("created_at[gt]");
        }
        init { this._rawQueryData.Set("created_at[gt]", value); }
    }

    public System::DateTimeOffset? CreatedAtGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>("created_at[gte]");
        }
        init { this._rawQueryData.Set("created_at[gte]", value); }
    }

    public System::DateTimeOffset? CreatedAtLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>("created_at[lt]");
        }
        init { this._rawQueryData.Set("created_at[lt]", value); }
    }

    public System::DateTimeOffset? CreatedAtLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<System::DateTimeOffset>("created_at[lte]");
        }
        init { this._rawQueryData.Set("created_at[lte]", value); }
    }

    /// <summary>
    /// The ledger currency or custom pricing unit to use.
    /// </summary>
    public string? Currency
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("currency");
        }
        init { this._rawQueryData.Set("currency", value); }
    }

    /// <summary>
    /// Cursor for pagination. This can be populated by the `next_cursor` value returned
    /// from the initial request.
    /// </summary>
    public string? Cursor
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("cursor");
        }
        init { this._rawQueryData.Set("cursor", value); }
    }

    public ApiEnum<string, LedgerListByExternalIDParamsEntryStatus>? EntryStatus
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, LedgerListByExternalIDParamsEntryStatus>
            >("entry_status");
        }
        init { this._rawQueryData.Set("entry_status", value); }
    }

    public ApiEnum<string, LedgerListByExternalIDParamsEntryType>? EntryType
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<
                ApiEnum<string, LedgerListByExternalIDParamsEntryType>
            >("entry_type");
        }
        init { this._rawQueryData.Set("entry_type", value); }
    }

    /// <summary>
    /// The number of items to fetch. Defaults to 20.
    /// </summary>
    public long? Limit
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("limit");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("limit", value);
        }
    }

    public string? MinimumAmount
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("minimum_amount");
        }
        init { this._rawQueryData.Set("minimum_amount", value); }
    }

    public LedgerListByExternalIDParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LedgerListByExternalIDParams(LedgerListByExternalIDParams ledgerListByExternalIDParams)
        : base(ledgerListByExternalIDParams)
    {
        this.ExternalCustomerID = ledgerListByExternalIDParams.ExternalCustomerID;
    }
#pragma warning restore CS8618

    public LedgerListByExternalIDParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LedgerListByExternalIDParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string externalCustomerID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.ExternalCustomerID = externalCustomerID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static LedgerListByExternalIDParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string externalCustomerID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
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
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(LedgerListByExternalIDParams? other)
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
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/customers/external_customer_id/{0}/credits/ledger",
                    ParamsBase.EscapePathParam(this.ExternalCustomerID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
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

[JsonConverter(typeof(LedgerListByExternalIDParamsEntryStatusConverter))]
public enum LedgerListByExternalIDParamsEntryStatus
{
    Committed,
    Pending,
}

sealed class LedgerListByExternalIDParamsEntryStatusConverter
    : JsonConverter<LedgerListByExternalIDParamsEntryStatus>
{
    public override LedgerListByExternalIDParamsEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "committed" => LedgerListByExternalIDParamsEntryStatus.Committed,
            "pending" => LedgerListByExternalIDParamsEntryStatus.Pending,
            _ => (LedgerListByExternalIDParamsEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerListByExternalIDParamsEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                LedgerListByExternalIDParamsEntryStatus.Committed => "committed",
                LedgerListByExternalIDParamsEntryStatus.Pending => "pending",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(LedgerListByExternalIDParamsEntryTypeConverter))]
public enum LedgerListByExternalIDParamsEntryType
{
    Increment,
    Decrement,
    ExpirationChange,
    CreditBlockExpiry,
    Void,
    VoidInitiated,
    Amendment,
}

sealed class LedgerListByExternalIDParamsEntryTypeConverter
    : JsonConverter<LedgerListByExternalIDParamsEntryType>
{
    public override LedgerListByExternalIDParamsEntryType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "increment" => LedgerListByExternalIDParamsEntryType.Increment,
            "decrement" => LedgerListByExternalIDParamsEntryType.Decrement,
            "expiration_change" => LedgerListByExternalIDParamsEntryType.ExpirationChange,
            "credit_block_expiry" => LedgerListByExternalIDParamsEntryType.CreditBlockExpiry,
            "void" => LedgerListByExternalIDParamsEntryType.Void,
            "void_initiated" => LedgerListByExternalIDParamsEntryType.VoidInitiated,
            "amendment" => LedgerListByExternalIDParamsEntryType.Amendment,
            _ => (LedgerListByExternalIDParamsEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        LedgerListByExternalIDParamsEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                LedgerListByExternalIDParamsEntryType.Increment => "increment",
                LedgerListByExternalIDParamsEntryType.Decrement => "decrement",
                LedgerListByExternalIDParamsEntryType.ExpirationChange => "expiration_change",
                LedgerListByExternalIDParamsEntryType.CreditBlockExpiry => "credit_block_expiry",
                LedgerListByExternalIDParamsEntryType.Void => "void",
                LedgerListByExternalIDParamsEntryType.VoidInitiated => "void_initiated",
                LedgerListByExternalIDParamsEntryType.Amendment => "amendment",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
