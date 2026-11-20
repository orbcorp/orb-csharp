using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Webhooks;

/// <summary>
/// Issued when a license allocation is reset.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseAllocationResetWebhookEvent,
        SubscriptionLicenseAllocationResetWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionLicenseAllocationResetWebhookEvent : JsonModel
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
        SubscriptionLicenseAllocationResetWebhookEventPayloadStyle
    > PayloadStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventPayloadStyle>
            >("payload_style");
        }
        init { this._rawData.Set("payload_style", value); }
    }

    /// <summary>
    /// Fires at the start of a billing period when license allocations are replenished.
    /// Allocations sharing a billing period are batched into one message.
    /// </summary>
    public required SubscriptionLicenseAllocationResetWebhookEventProperties Properties
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionLicenseAllocationResetWebhookEventProperties>(
                "properties"
            );
        }
        init { this._rawData.Set("properties", value); }
    }

    /// <summary>
    /// The subscription in a license or grouped cost webhook payload: its status,
    /// dates, plan and customer.
    /// </summary>
    public required SubscriptionLicenseAllocationResetWebhookEventSubscription Subscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionLicenseAllocationResetWebhookEventSubscription>(
                "subscription"
            );
        }
        init { this._rawData.Set("subscription", value); }
    }

    /// <summary>
    /// The event this payload describes.
    /// </summary>
    public required ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventType>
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

    public SubscriptionLicenseAllocationResetWebhookEvent() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseAllocationResetWebhookEvent(
        SubscriptionLicenseAllocationResetWebhookEvent subscriptionLicenseAllocationResetWebhookEvent
    )
        : base(subscriptionLicenseAllocationResetWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionLicenseAllocationResetWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseAllocationResetWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseAllocationResetWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseAllocationResetWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseAllocationResetWebhookEventFromRaw
    : IFromRawJson<SubscriptionLicenseAllocationResetWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionLicenseAllocationResetWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionLicenseAllocationResetWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The serialization style this payload was rendered in, as configured on the endpoint.
/// </summary>
[JsonConverter(typeof(SubscriptionLicenseAllocationResetWebhookEventPayloadStyleConverter))]
public enum SubscriptionLicenseAllocationResetWebhookEventPayloadStyle
{
    Expanded,
    Standard,
}

sealed class SubscriptionLicenseAllocationResetWebhookEventPayloadStyleConverter
    : JsonConverter<SubscriptionLicenseAllocationResetWebhookEventPayloadStyle>
{
    public override SubscriptionLicenseAllocationResetWebhookEventPayloadStyle Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expanded" => SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded,
            "standard" => SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Standard,
            _ => (SubscriptionLicenseAllocationResetWebhookEventPayloadStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseAllocationResetWebhookEventPayloadStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Expanded => "expanded",
                SubscriptionLicenseAllocationResetWebhookEventPayloadStyle.Standard => "standard",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Fires at the start of a billing period when license allocations are replenished.
/// Allocations sharing a billing period are batched into one message.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseAllocationResetWebhookEventProperties,
        SubscriptionLicenseAllocationResetWebhookEventPropertiesFromRaw
    >)
)]
public sealed record class SubscriptionLicenseAllocationResetWebhookEventProperties : JsonModel
{
    public required IReadOnlyList<ResetAllocation> ResetAllocations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ResetAllocation>>(
                "reset_allocations"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ResetAllocation>>(
                "reset_allocations",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required System::DateTimeOffset TimeframeEnd
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timeframe_end");
        }
        init { this._rawData.Set("timeframe_end", value); }
    }

    public required System::DateTimeOffset TimeframeStart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("timeframe_start");
        }
        init { this._rawData.Set("timeframe_start", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.ResetAllocations)
        {
            item.Validate();
        }
        _ = this.TimeframeEnd;
        _ = this.TimeframeStart;
    }

    public SubscriptionLicenseAllocationResetWebhookEventProperties() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseAllocationResetWebhookEventProperties(
        SubscriptionLicenseAllocationResetWebhookEventProperties subscriptionLicenseAllocationResetWebhookEventProperties
    )
        : base(subscriptionLicenseAllocationResetWebhookEventProperties) { }
#pragma warning restore CS8618

    public SubscriptionLicenseAllocationResetWebhookEventProperties(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseAllocationResetWebhookEventProperties(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseAllocationResetWebhookEventPropertiesFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseAllocationResetWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseAllocationResetWebhookEventPropertiesFromRaw
    : IFromRawJson<SubscriptionLicenseAllocationResetWebhookEventProperties>
{
    /// <inheritdoc/>
    public SubscriptionLicenseAllocationResetWebhookEventProperties FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionLicenseAllocationResetWebhookEventProperties.FromRawUnchecked(rawData);
}

/// <summary>
/// A license allocation replenished at the start of a billing period.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ResetAllocation, ResetAllocationFromRaw>))]
public sealed record class ResetAllocation : JsonModel
{
    public required string AllocationAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("allocation_amount");
        }
        init { this._rawData.Set("allocation_amount", value); }
    }

    public required string LicenseTypeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("license_type_id");
        }
        init { this._rawData.Set("license_type_id", value); }
    }

    public required string PricingUnitID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("pricing_unit_id");
        }
        init { this._rawData.Set("pricing_unit_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AllocationAmount;
        _ = this.LicenseTypeID;
        _ = this.PricingUnitID;
    }

    public ResetAllocation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ResetAllocation(ResetAllocation resetAllocation)
        : base(resetAllocation) { }
#pragma warning restore CS8618

    public ResetAllocation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ResetAllocation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ResetAllocationFromRaw.FromRawUnchecked"/>
    public static ResetAllocation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ResetAllocationFromRaw : IFromRawJson<ResetAllocation>
{
    /// <inheritdoc/>
    public ResetAllocation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ResetAllocation.FromRawUnchecked(rawData);
}

/// <summary>
/// The subscription in a license or grouped cost webhook payload: its status, dates,
/// plan and customer.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseAllocationResetWebhookEventSubscription,
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionFromRaw
    >)
)]
public sealed record class SubscriptionLicenseAllocationResetWebhookEventSubscription : JsonModel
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

    public required SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan>(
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
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus
    > Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus>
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

    public SubscriptionLicenseAllocationResetWebhookEventSubscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseAllocationResetWebhookEventSubscription(
        SubscriptionLicenseAllocationResetWebhookEventSubscription subscriptionLicenseAllocationResetWebhookEventSubscription
    )
        : base(subscriptionLicenseAllocationResetWebhookEventSubscription) { }
#pragma warning restore CS8618

    public SubscriptionLicenseAllocationResetWebhookEventSubscription(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseAllocationResetWebhookEventSubscription(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseAllocationResetWebhookEventSubscriptionFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseAllocationResetWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseAllocationResetWebhookEventSubscriptionFromRaw
    : IFromRawJson<SubscriptionLicenseAllocationResetWebhookEventSubscription>
{
    /// <inheritdoc/>
    public SubscriptionLicenseAllocationResetWebhookEventSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionLicenseAllocationResetWebhookEventSubscription.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan,
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlanFromRaw
    >)
)]
public sealed record class SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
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

    public SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan(
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan subscriptionLicenseAllocationResetWebhookEventSubscriptionPlan
    )
        : base(subscriptionLicenseAllocationResetWebhookEventSubscriptionPlan) { }
#pragma warning restore CS8618

    public SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlanFromRaw.FromRawUnchecked"/>
    public static SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlanFromRaw
    : IFromRawJson<SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan>
{
    /// <inheritdoc/>
    public SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionLicenseAllocationResetWebhookEventSubscriptionPlan.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatusConverter))]
public enum SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatusConverter
    : JsonConverter<SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus>
{
    public override SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active,
            "ended" => SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Ended,
            "upcoming" => SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Upcoming,
            _ => (SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Active => "active",
                SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Ended => "ended",
                SubscriptionLicenseAllocationResetWebhookEventSubscriptionStatus.Upcoming =>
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
[JsonConverter(typeof(SubscriptionLicenseAllocationResetWebhookEventTypeConverter))]
public enum SubscriptionLicenseAllocationResetWebhookEventType
{
    SubscriptionLicenseAllocationReset,
}

sealed class SubscriptionLicenseAllocationResetWebhookEventTypeConverter
    : JsonConverter<SubscriptionLicenseAllocationResetWebhookEventType>
{
    public override SubscriptionLicenseAllocationResetWebhookEventType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "subscription.license_allocation_reset" =>
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset,
            _ => (SubscriptionLicenseAllocationResetWebhookEventType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionLicenseAllocationResetWebhookEventType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionLicenseAllocationResetWebhookEventType.SubscriptionLicenseAllocationReset =>
                    "subscription.license_allocation_reset",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
