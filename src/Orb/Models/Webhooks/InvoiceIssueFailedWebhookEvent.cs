using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Models = Orb.Models;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when an invoice issue attempt fails.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        InvoiceIssueFailedWebhookEvent,
        InvoiceIssueFailedWebhookEventFromRaw
    >)
)]
public sealed record class InvoiceIssueFailedWebhookEvent : JsonModel
{
    /// <summary>
    /// The ID of this webhook event.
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
    /// The time at which this event was created, to the second.
    /// </summary>
    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// An [`Invoice`](/core-concepts#invoice) is a fundamental billing entity, representing
    /// the request for payment for a single subscription. This includes a set of
    /// line items, which correspond to prices in the subscription's plan and can
    /// represent fixed recurring fees or usage-based fees. They are generated at
    /// the end of a billing period, or as the result of an action, such as a cancellation.
    /// </summary>
    public required Models::Invoice Invoice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Models::Invoice>("invoice");
        }
        init { this._rawData.Set("invoice", value); }
    }

    /// <summary>
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<string, InvoiceIssueFailedWebhookEventPayloadStyle> PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceIssueFailedWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required InvoiceIssueFailedWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<InvoiceIssueFailedWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, InvoiceIssueFailedWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, InvoiceIssueFailedWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.Invoice.Validate();
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Type.Validate();
    }

    public InvoiceIssueFailedWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceIssueFailedWebhookEvent(
        InvoiceIssueFailedWebhookEvent invoiceIssueFailedWebhookEvent
    )
        : base(invoiceIssueFailedWebhookEvent) { }
#pragma warning restore CS8618

    public InvoiceIssueFailedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceIssueFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceIssueFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static InvoiceIssueFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceIssueFailedWebhookEventFromRaw : IFromRawJson<InvoiceIssueFailedWebhookEvent>
{
    /// <inheritdoc/>
    public InvoiceIssueFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceIssueFailedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(InvoiceIssueFailedWebhookEventPayloadStyleConverter))]
public enum InvoiceIssueFailedWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class InvoiceIssueFailedWebhookEventPayloadStyleConverter
    : JsonConverter<InvoiceIssueFailedWebhookEventPayloadStyle>
{
    public override InvoiceIssueFailedWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => InvoiceIssueFailedWebhookEventPayloadStyle.Expanded,
            "standard" => InvoiceIssueFailedWebhookEventPayloadStyle.Standard,
            _ => (InvoiceIssueFailedWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceIssueFailedWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceIssueFailedWebhookEventPayloadStyle.Expanded => "expanded",
                InvoiceIssueFailedWebhookEventPayloadStyle.Standard => "standard",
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
        InvoiceIssueFailedWebhookEventProperties,
        InvoiceIssueFailedWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class InvoiceIssueFailedWebhookEventProperties : JsonModel
{
    public required string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Reason;
    }

    public InvoiceIssueFailedWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceIssueFailedWebhookEventProperties(
        InvoiceIssueFailedWebhookEventProperties invoiceIssueFailedWebhookEventProperties
    )
        : base(invoiceIssueFailedWebhookEventProperties) { }
#pragma warning restore CS8618

    public InvoiceIssueFailedWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceIssueFailedWebhookEventProperties(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceIssueFailedWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static InvoiceIssueFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvoiceIssueFailedWebhookEventProperties(string? reason)
        : this()
    {
        this.Reason = reason;
    }
}

class InvoiceIssueFailedWebhookEventPropertiesFromRaw
    : IFromRawJson<InvoiceIssueFailedWebhookEventProperties>
{
    /// <inheritdoc/>
    public InvoiceIssueFailedWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => InvoiceIssueFailedWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(InvoiceIssueFailedWebhookEventTypeConverter))]
public enum InvoiceIssueFailedWebhookEventType
{
    InvoiceIssueFailed,
}

sealed class InvoiceIssueFailedWebhookEventTypeConverter
    : JsonConverter<InvoiceIssueFailedWebhookEventType>
{
    public override InvoiceIssueFailedWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invoice.issue_failed" => InvoiceIssueFailedWebhookEventType.InvoiceIssueFailed,
            _ => (InvoiceIssueFailedWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceIssueFailedWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceIssueFailedWebhookEventType.InvoiceIssueFailed => "invoice.issue_failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
