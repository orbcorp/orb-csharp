using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Customers.Credits;

[JsonConverter(
    typeof(JsonModelConverter<
        CreditFetchBalanceByExternalIDResponse,
        CreditFetchBalanceByExternalIDResponseFromRaw
    >)
)]
public sealed record class CreditFetchBalanceByExternalIDResponse : JsonModel
{
    /// <summary>
    /// The customer's available credit balance: the sum of `balance` across their
    /// `active` credit blocks.
    /// </summary>
    public required double Balance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("balance");
        }
        init { this._rawData.Set("balance", value); }
    }

    /// <summary>
    /// The currency or custom pricing unit the balances are denominated in. Null
    /// when no `currency` is passed and the customer has no credit ledger, in which
    /// case every balance is `0`.
    /// </summary>
    public required string? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The balance that expires on `next_expiry_date`. Null if `next_expiry_date`
    /// is null.
    /// </summary>
    public required double? NextExpiryBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("next_expiry_balance");
        }
        init { this._rawData.Set("next_expiry_balance", value); }
    }

    /// <summary>
    /// The earliest `expiry_date` among active credit blocks. Null if none of them expire.
    /// </summary>
    public required DateTimeOffset? NextExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("next_expiry_date");
        }
        init { this._rawData.Set("next_expiry_date", value); }
    }

    /// <summary>
    /// The total balance of credit blocks in `pending_payment` status. Not included
    /// in `balance` until the invoice that funds them is paid.
    /// </summary>
    public required double PendingPaymentBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("pending_payment_balance");
        }
        init { this._rawData.Set("pending_payment_balance", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Balance;
        _ = this.Currency;
        _ = this.NextExpiryBalance;
        _ = this.NextExpiryDate;
        _ = this.PendingPaymentBalance;
    }

    public CreditFetchBalanceByExternalIDResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditFetchBalanceByExternalIDResponse(
        CreditFetchBalanceByExternalIDResponse creditFetchBalanceByExternalIDResponse
    )
        : base(creditFetchBalanceByExternalIDResponse) { }
#pragma warning restore CS8618

    public CreditFetchBalanceByExternalIDResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditFetchBalanceByExternalIDResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditFetchBalanceByExternalIDResponseFromRaw.FromRawUnchecked"/>
    public static CreditFetchBalanceByExternalIDResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditFetchBalanceByExternalIDResponseFromRaw
    : IFromRawJson<CreditFetchBalanceByExternalIDResponse>
{
    /// <inheritdoc/>
    public CreditFetchBalanceByExternalIDResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditFetchBalanceByExternalIDResponse.FromRawUnchecked(rawData);
}
