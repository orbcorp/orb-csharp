using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Customers;

/// <summary>
/// Creates a portal session for the customer, returning a short-lived URL that provides
/// authenticated access to the customer's billing portal. The session expires after
/// `expires_in_minutes` (default 60, max 180). By default, creating a new session
/// invalidates any other active portal sessions for the customer; pass `invalidate_existing=false`
/// to allow concurrent sessions.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class CustomerCreatePortalSessionByExternalIDParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ExternalCustomerID { get; init; }

    /// <summary>
    /// Duration in minutes until the portal session expires. Defaults to 60. Maximum 180.
    /// </summary>
    public long? ExpiresInMinutes
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<long>("expires_in_minutes");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("expires_in_minutes", value);
        }
    }

    /// <summary>
    /// When true (default), creating this session soft-deletes any other active
    /// portal sessions for the customer. Set to false to allow concurrent sessions
    /// — useful when minting portal links for multiple authenticated end-users at
    /// once. The customer's permanent portal link (if any) is never invalidated
    /// by this.
    /// </summary>
    public bool? InvalidateExisting
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("invalidate_existing");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("invalidate_existing", value);
        }
    }

    public CustomerCreatePortalSessionByExternalIDParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerCreatePortalSessionByExternalIDParams(
        CustomerCreatePortalSessionByExternalIDParams customerCreatePortalSessionByExternalIDParams
    )
        : base(customerCreatePortalSessionByExternalIDParams)
    {
        this.ExternalCustomerID = customerCreatePortalSessionByExternalIDParams.ExternalCustomerID;

        this._rawBodyData = new(customerCreatePortalSessionByExternalIDParams._rawBodyData);
    }
#pragma warning restore CS8618

    public CustomerCreatePortalSessionByExternalIDParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerCreatePortalSessionByExternalIDParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string externalCustomerID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ExternalCustomerID = externalCustomerID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static CustomerCreatePortalSessionByExternalIDParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string externalCustomerID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(CustomerCreatePortalSessionByExternalIDParams? other)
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
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/customers/external_customer_id/{0}/portal_sessions",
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
