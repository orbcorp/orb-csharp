using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Customers;

[JsonConverter(
    typeof(JsonModelConverter<
        CustomerCreatePortalSessionByExternalIDResponse,
        CustomerCreatePortalSessionByExternalIDResponseFromRaw
    >)
)]
public sealed record class CustomerCreatePortalSessionByExternalIDResponse : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public required DateTimeOffset? ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    public required string Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.ExpiresAt;
        _ = this.Url;
    }

    public CustomerCreatePortalSessionByExternalIDResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreatePortalSessionByExternalIDResponse(
        CustomerCreatePortalSessionByExternalIDResponse customerCreatePortalSessionByExternalIDResponse
    )
        : base(customerCreatePortalSessionByExternalIDResponse) { }
#pragma warning restore CS8618

    public CustomerCreatePortalSessionByExternalIDResponse(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreatePortalSessionByExternalIDResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerCreatePortalSessionByExternalIDResponseFromRaw.FromRawUnchecked"/>
    public static CustomerCreatePortalSessionByExternalIDResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerCreatePortalSessionByExternalIDResponseFromRaw
    : IFromRawJson<CustomerCreatePortalSessionByExternalIDResponse>
{
    /// <inheritdoc/>
    public CustomerCreatePortalSessionByExternalIDResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerCreatePortalSessionByExternalIDResponse.FromRawUnchecked(rawData);
}
