using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Customers.Credits;

/// <summary>
/// Returns a paginated list of unexpired, non-zero credit blocks for a customer.
///
/// <para>If `include_all_blocks` is set to `true`, all credit blocks (including
/// expired and depleted blocks) will be included in the response.</para>
///
/// <para>Note that `currency` defaults to credits if not specified. To use a real
/// world currency, set `currency` to an ISO 4217 string.</para>
///
/// <para>Results can be filtered by the block's `effective_date` using the `effective_date[gte]`,
/// `effective_date[gt]`, `effective_date[lt]`, and `effective_date[lte]` query parameters.
/// This filters on when the credit block becomes effective, which may differ from
/// creation time for backdated credits.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CreditListByExternalIDParams : ParamsBase
{
    public string? ExternalCustomerID { get; init; }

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

    public DateTimeOffset? EffectiveDateGt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("effective_date[gt]");
        }
        init { this._rawQueryData.Set("effective_date[gt]", value); }
    }

    public DateTimeOffset? EffectiveDateGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("effective_date[gte]");
        }
        init { this._rawQueryData.Set("effective_date[gte]", value); }
    }

    public DateTimeOffset? EffectiveDateLt
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("effective_date[lt]");
        }
        init { this._rawQueryData.Set("effective_date[lt]", value); }
    }

    public DateTimeOffset? EffectiveDateLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("effective_date[lte]");
        }
        init { this._rawQueryData.Set("effective_date[lte]", value); }
    }

    /// <summary>
    /// If set to True, all expired and depleted blocks, as well as active block
    /// will be returned.
    /// </summary>
    public bool? IncludeAllBlocks
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("include_all_blocks");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("include_all_blocks", value);
        }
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

    public CreditListByExternalIDParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditListByExternalIDParams(CreditListByExternalIDParams creditListByExternalIDParams)
        : base(creditListByExternalIDParams)
    {
        this.ExternalCustomerID = creditListByExternalIDParams.ExternalCustomerID;
    }
#pragma warning restore CS8618

    public CreditListByExternalIDParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditListByExternalIDParams(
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
    public static CreditListByExternalIDParams FromRawUnchecked(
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

    public virtual bool Equals(CreditListByExternalIDParams? other)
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

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/customers/external_customer_id/{0}/credits",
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
