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

namespace Orb.Models.WebhookEndpoints;

/// <summary>
/// This endpoint updates a webhook endpoint's URL or the event types sent to it.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class WebhookEndpointUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? WebhookEndpointID { get; init; }

    /// <summary>
    /// The webhook event types to send to this endpoint. Null sends every event type
    /// currently available to the account; omit to leave them unchanged.
    /// </summary>
    public IReadOnlyList<string>? EnabledEventTypes
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>(
                "enabled_event_types"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "enabled_event_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The payload style of the webhook events sent to this endpoint. Applies to
    /// events created after the change; omit to leave it unchanged.
    /// </summary>
    public ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle>? PayloadStyle
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<
                ApiEnum<string, WebhookEndpointUpdateParamsPayloadStyle>
            >("payload_style");
        }
        init { this._rawBodyData.Set("payload_style", value); }
    }

    /// <summary>
    /// The HTTPS URL that Orb sends webhook events to.
    /// </summary>
    public string? UrlValue
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("url");
        }
        init { this._rawBodyData.Set("url", value); }
    }

    public WebhookEndpointUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookEndpointUpdateParams(WebhookEndpointUpdateParams webhookEndpointUpdateParams)
        : base(webhookEndpointUpdateParams)
    {
        this.WebhookEndpointID = webhookEndpointUpdateParams.WebhookEndpointID;

        this._rawBodyData = new(webhookEndpointUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public WebhookEndpointUpdateParams(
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
    WebhookEndpointUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string webhookEndpointID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.WebhookEndpointID = webhookEndpointID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static WebhookEndpointUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string webhookEndpointID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            webhookEndpointID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["WebhookEndpointID"] = JsonSerializer.SerializeToElement(
                        this.WebhookEndpointID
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

    public virtual bool Equals(WebhookEndpointUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (
                this.WebhookEndpointID?.Equals(other.WebhookEndpointID)
                ?? other.WebhookEndpointID == null
            )
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/webhook_endpoints/{0}",
                    ParamsBase.EscapePathParam(this.WebhookEndpointID)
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

/// <summary>
/// The payload style of the webhook events sent to this endpoint. Applies to events
/// created after the change; omit to leave it unchanged.
/// </summary>
[JsonConverter(typeof(WebhookEndpointUpdateParamsPayloadStyleConverter))]
public enum WebhookEndpointUpdateParamsPayloadStyle
{
    Expanded,
    Standard,
}

sealed class WebhookEndpointUpdateParamsPayloadStyleConverter
    : JsonConverter<WebhookEndpointUpdateParamsPayloadStyle>
{
    public override WebhookEndpointUpdateParamsPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => WebhookEndpointUpdateParamsPayloadStyle.Expanded,
            "standard" => WebhookEndpointUpdateParamsPayloadStyle.Standard,
            _ => (WebhookEndpointUpdateParamsPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        WebhookEndpointUpdateParamsPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                WebhookEndpointUpdateParamsPayloadStyle.Expanded => "expanded",
                WebhookEndpointUpdateParamsPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
