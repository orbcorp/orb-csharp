using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.DimensionalPriceGroups;

/// <summary>
/// This endpoint returns a dimensional price group identified by its ID. A dimensional
/// price group partitions the result of a billable metric by a set of dimensions,
/// and the prices in the group specify which partition their usage is derived from.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class DimensionalPriceGroupRetrieveParams : ParamsBase
{
    public string? DimensionalPriceGroupID { get; init; }

    public DimensionalPriceGroupRetrieveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DimensionalPriceGroupRetrieveParams(
        DimensionalPriceGroupRetrieveParams dimensionalPriceGroupRetrieveParams
    )
        : base(dimensionalPriceGroupRetrieveParams)
    {
        this.DimensionalPriceGroupID = dimensionalPriceGroupRetrieveParams.DimensionalPriceGroupID;
    }
#pragma warning restore CS8618

    public DimensionalPriceGroupRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DimensionalPriceGroupRetrieveParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string dimensionalPriceGroupID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.DimensionalPriceGroupID = dimensionalPriceGroupID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static DimensionalPriceGroupRetrieveParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string dimensionalPriceGroupID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            dimensionalPriceGroupID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["DimensionalPriceGroupID"] = JsonSerializer.SerializeToElement(
                        this.DimensionalPriceGroupID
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

    public virtual bool Equals(DimensionalPriceGroupRetrieveParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.DimensionalPriceGroupID?.Equals(other.DimensionalPriceGroupID)
                ?? other.DimensionalPriceGroupID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/dimensional_price_groups/{0}",
                    ParamsBase.EscapePathParam(this.DimensionalPriceGroupID)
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
