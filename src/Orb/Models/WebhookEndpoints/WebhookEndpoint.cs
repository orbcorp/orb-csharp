using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.WebhookEndpoints;

/// <summary>
/// A webhook endpoint is an HTTPS URL that Orb sends [webhook events](/integrations-and-exports/webhooks) to.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<WebhookEndpoint, WebhookEndpointFromRaw>))]
public sealed record class WebhookEndpoint : JsonModel
{
    /// <summary>
    /// The Orb-assigned unique identifier for the webhook endpoint.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The time the webhook endpoint was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Whether Orb sends webhook events to this endpoint.
    /// </summary>
    public required bool Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// The webhook event types sent to this endpoint. If null, all event types are sent.
    /// </summary>
    public required IReadOnlyList<string>? EnabledEventTypes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("enabled_event_types");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "enabled_event_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The HTTPS URL that Orb sends webhook events to.
    /// </summary>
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
        _ = this.Enabled;
        _ = this.EnabledEventTypes;
        _ = this.Url;
    }

    public WebhookEndpoint() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookEndpoint(WebhookEndpoint webhookEndpoint)
        : base(webhookEndpoint) { }
#pragma warning restore CS8618

    public WebhookEndpoint(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookEndpoint(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WebhookEndpointFromRaw.FromRawUnchecked"/>
    public static WebhookEndpoint FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WebhookEndpointFromRaw : IFromRawJson<WebhookEndpoint>
{
    /// <inheritdoc/>
    public WebhookEndpoint FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        WebhookEndpoint.FromRawUnchecked(rawData);
}
