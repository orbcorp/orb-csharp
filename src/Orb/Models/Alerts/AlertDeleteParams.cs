using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Alerts;

/// <summary>
/// This endpoint deletes a subscription or customer-scoped alert. The alert is soft-deleted:
/// it stops firing immediately and no longer appears in fetch or list responses,
/// while the underlying record is retained internally for audit.
///
/// <para>Plan-level alerts cannot be deleted via the API — disable them instead
/// (`POST /v1/alerts/{alert_configuration_id}/disable`). Their removal would need
/// to be unwound from every subscription the alert was propagated to, which isn't
/// supported yet.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class AlertDeleteParams : ParamsBase
{
    public string? AlertConfigurationID { get; init; }

    public AlertDeleteParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AlertDeleteParams(AlertDeleteParams alertDeleteParams)
        : base(alertDeleteParams)
    {
        this.AlertConfigurationID = alertDeleteParams.AlertConfigurationID;
    }
#pragma warning restore CS8618

    public AlertDeleteParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AlertDeleteParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string alertConfigurationID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.AlertConfigurationID = alertConfigurationID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static AlertDeleteParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string alertConfigurationID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            alertConfigurationID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["AlertConfigurationID"] = JsonSerializer.SerializeToElement(
                        this.AlertConfigurationID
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

    public virtual bool Equals(AlertDeleteParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.AlertConfigurationID?.Equals(other.AlertConfigurationID)
                ?? other.AlertConfigurationID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/alerts/{0}",
                    ParamsBase.EscapePathParam(this.AlertConfigurationID)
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
