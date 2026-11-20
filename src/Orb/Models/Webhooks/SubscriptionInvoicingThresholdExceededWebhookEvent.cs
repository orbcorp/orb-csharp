using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a subscription's invoicing threshold is exceeded and an evaluation
/// is performed.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionInvoicingThresholdExceededWebhookEvent,
        SubscriptionInvoicingThresholdExceededWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionInvoicingThresholdExceededWebhookEvent : JsonModel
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
    /// The serialization style this payload was rendered in, as configured on the endpoint.
    /// </summary>
    public required ApiEnum<
        string,
        SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    public required SubscriptionInvoicingThresholdExceededWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionInvoicingThresholdExceededWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The subscription in a license or grouped cost webhook payload: its status,
    /// dates, plan and customer.
    /// </summary>
    public required SubscriptionInvoicingThresholdExceededWebhookEventSubscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionInvoicingThresholdExceededWebhookEventSubscription>(
                "subscription"
            );
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionInvoicingThresholdExceededWebhookEventType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        this.PayloadStyle.Validate();
        this.Properties.Validate();
        this.Subscription.Validate();
        this.Type.Validate();
    }

    public SubscriptionInvoicingThresholdExceededWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionInvoicingThresholdExceededWebhookEvent(
        SubscriptionInvoicingThresholdExceededWebhookEvent subscriptionInvoicingThresholdExceededWebhookEvent
    )
        : base(subscriptionInvoicingThresholdExceededWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionInvoicingThresholdExceededWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionInvoicingThresholdExceededWebhookEvent(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionInvoicingThresholdExceededWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionInvoicingThresholdExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionInvoicingThresholdExceededWebhookEventFromRaw
    : IFromRawJson<SubscriptionInvoicingThresholdExceededWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionInvoicingThresholdExceededWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionInvoicingThresholdExceededWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyleConverter))]
public enum SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle>
{
    public override SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Expanded =>
                    "expanded",
                SubscriptionInvoicingThresholdExceededWebhookEventPayloadStyle.Standard =>
                    "standard",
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
        SubscriptionInvoicingThresholdExceededWebhookEventProperties,
        SubscriptionInvoicingThresholdExceededWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionInvoicingThresholdExceededWebhookEventProperties : JsonModel
{
    public required string EvaluatedAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("evaluated_amount");
        }
        init { this._rawData.Set("evaluated_amount", value); }
    }

    public required string InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public required string InvoicingThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoicing_threshold");
        }
        init { this._rawData.Set("invoicing_threshold", value); }
    }

    public required bool ThresholdInvoiceCreated
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("threshold_invoice_created");
        }
        init { this._rawData.Set("threshold_invoice_created", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EvaluatedAmount;
        _ = this.InvoiceID;
        _ = this.InvoicingThreshold;
        _ = this.ThresholdInvoiceCreated;
    }

    public SubscriptionInvoicingThresholdExceededWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionInvoicingThresholdExceededWebhookEventProperties(
        SubscriptionInvoicingThresholdExceededWebhookEventProperties subscriptionInvoicingThresholdExceededWebhookEventProperties
    )
        : base(subscriptionInvoicingThresholdExceededWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionInvoicingThresholdExceededWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionInvoicingThresholdExceededWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionInvoicingThresholdExceededWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionInvoicingThresholdExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionInvoicingThresholdExceededWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionInvoicingThresholdExceededWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionInvoicingThresholdExceededWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionInvoicingThresholdExceededWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// The subscription in a license or grouped cost webhook payload: its status, dates,
/// plan and customer.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionInvoicingThresholdExceededWebhookEventSubscription,
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionFromRaw
    >)
)]
public sealed record class SubscriptionInvoicingThresholdExceededWebhookEventSubscription
    : JsonModel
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

    public required CustomerMinified Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerMinified>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    public required System::DateTimeOffset? EndDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("end_date");
        }
        init { this._rawData.Set("end_date", value); }
    }

    public required SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan>(
                "plan"
            );
        }
        init { this._rawData.Set("plan", value); }
    }

    public required System::DateTimeOffset StartDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start_date");
        }
        init { this._rawData.Set("start_date", value); }
    }

    public required ApiEnum<
        string,
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
    > Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
                >
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Customer.Validate();
        _ = this.EndDate;
        this.Plan?.Validate();
        _ = this.StartDate;
        this.Status.Validate();
    }

    public SubscriptionInvoicingThresholdExceededWebhookEventSubscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionInvoicingThresholdExceededWebhookEventSubscription(
        SubscriptionInvoicingThresholdExceededWebhookEventSubscription subscriptionInvoicingThresholdExceededWebhookEventSubscription
    )
        : base(subscriptionInvoicingThresholdExceededWebhookEventSubscription) { }
#pragma warning restore CS8618

    public SubscriptionInvoicingThresholdExceededWebhookEventSubscription(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionInvoicingThresholdExceededWebhookEventSubscription(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionFromRaw.FromRawUnchecked"/>
    public static SubscriptionInvoicingThresholdExceededWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionFromRaw
    : IFromRawJson<SubscriptionInvoicingThresholdExceededWebhookEventSubscription>
{
    /// <inheritdoc/>
    public SubscriptionInvoicingThresholdExceededWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionInvoicingThresholdExceededWebhookEventSubscription.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan,
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlanFromRaw
    >)
)]
public sealed record class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
    : JsonModel
{
    public required string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// An optional user-defined ID for this plan resource, used throughout the system
    /// as an alias for this Plan. Use this field to identify a plan by an existing
    /// identifier in your system.
    /// </summary>
    public required string? ExternalPlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_plan_id");
        }
        init { this._rawData.Set("external_plan_id", value); }
    }

    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The id of the default billing entity of this plan.
    /// </summary>
    public string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ExternalPlanID;
        _ = this.Name;
        _ = this.BillingEntityID;
    }

    public SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan(
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan subscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan
    )
        : base(subscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan) { }
#pragma warning restore CS8618

    public SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlanFromRaw
    : IFromRawJson<SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan>
{
    /// <inheritdoc/>
    public SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionPlan.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatusConverter)
)]
public enum SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatusConverter
    : JsonConverter<SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus>
{
    public override SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active,
            "ended" => SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Ended,
            "upcoming" =>
                SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Upcoming,
            _ => (SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Active =>
                    "active",
                SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Ended =>
                    "ended",
                SubscriptionInvoicingThresholdExceededWebhookEventSubscriptionStatus.Upcoming =>
                    "upcoming",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The event this payload describes.
/// </summary>
[JsonConverter(typeof(SubscriptionInvoicingThresholdExceededWebhookEventTypeConverter))]
public enum SubscriptionInvoicingThresholdExceededWebhookEventType
{
    SubscriptionInvoicingThresholdExceeded,
}

sealed class SubscriptionInvoicingThresholdExceededWebhookEventTypeConverter
    : JsonConverter<SubscriptionInvoicingThresholdExceededWebhookEventType>
{
    public override SubscriptionInvoicingThresholdExceededWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.invoicing_threshold_exceeded" =>
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded,
            _ => (SubscriptionInvoicingThresholdExceededWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionInvoicingThresholdExceededWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionInvoicingThresholdExceededWebhookEventType.SubscriptionInvoicingThresholdExceeded =>
                    "subscription.invoicing_threshold_exceeded",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
