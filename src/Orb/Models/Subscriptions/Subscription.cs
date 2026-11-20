using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers;
using Plans = Orb.Models.Plans;
using System = System;

namespace Orb.Models.Subscriptions;

/// <summary>
/// A [subscription](/core-concepts#subscription) represents the purchase of a plan
/// by a customer.
///
/// <para>By default, subscriptions begin on the day that they're created and renew
/// automatically for each billing cycle at the cadence that's configured in the
/// plan definition.</para>
///
/// <para>Subscriptions also default to **beginning of month alignment**, which means
/// the first invoice issued for the subscription will have pro-rated charges between
/// the `start_date` and the first of the following month. Subsequent billing periods
/// will always start and end on a month boundary (e.g. subsequent month starts for
/// monthly billing).</para>
///
/// <para>Depending on the plan configuration, any _flat_ recurring fees will be billed
/// either at the beginning (in-advance) or end (in-arrears) of each billing cycle.
/// Plans default to **in-advance billing**. Usage-based fees are billed in arrears
/// as usage is accumulated. In the normal course of events, you can expect an invoice
/// to contain usage-based charges for the previous period, and a recurring fee for
/// the following period.</para>
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Subscription, SubscriptionFromRaw>))]
public sealed record class Subscription : JsonModel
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

    /// <summary>
    /// The current plan phase that is active, only if the subscription's plan has phases.
    /// </summary>
    public required long? ActivePlanPhaseOrder
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("active_plan_phase_order");
        }
        init { this._rawData.Set("active_plan_phase_order", value); }
    }

    /// <summary>
    /// The adjustment intervals for this subscription sorted by the start_date of
    /// the adjustment interval.
    /// </summary>
    public required IReadOnlyList<AdjustmentInterval> AdjustmentIntervals
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<AdjustmentInterval>>(
                "adjustment_intervals"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<AdjustmentInterval>>(
                "adjustment_intervals",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Determines whether issued invoices for this subscription will automatically
    /// be charged with the saved payment method on the due date. This property defaults
    /// to the plan's behavior. If null, defaults to the customer's setting.
    /// </summary>
    public required bool? AutoCollection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("auto_collection");
        }
        init { this._rawData.Set("auto_collection", value); }
    }

    /// <summary>
    /// Determines whether invoices for this subscription will be automatically issued.
    /// This resolves the effective setting for the subscription: a subscription-level
    /// override if set, otherwise the customer-level setting, otherwise the account-level default.
    /// </summary>
    public required bool? AutoIssuance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("auto_issuance");
        }
        init { this._rawData.Set("auto_issuance", value); }
    }

    public required BillingCycleAnchorConfiguration BillingCycleAnchorConfiguration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BillingCycleAnchorConfiguration>(
                "billing_cycle_anchor_configuration"
            );
        }
        init { this._rawData.Set("billing_cycle_anchor_configuration", value); }
    }

    /// <summary>
    /// The day of the month on which the billing cycle is anchored. If the maximum
    /// number of days in a month is greater than this value, the last day of the
    /// month is the billing cycle day (e.g. billing_cycle_day=31 for April means
    /// the billing period begins on the 30th.
    /// </summary>
    public required long BillingCycleDay
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("billing_cycle_day");
        }
        init { this._rawData.Set("billing_cycle_day", value); }
    }

    /// <summary>
    /// The id of the billing entity that issues this subscription's invoices.
    /// </summary>
    public required string? BillingEntityID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("billing_entity_id");
        }
        init { this._rawData.Set("billing_entity_id", value); }
    }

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
    /// The end of the current billing period. This is an exclusive timestamp, such
    /// that the instant returned is not part of the billing period. Set to null for
    /// subscriptions that are not currently active.
    /// </summary>
    public required System::DateTimeOffset? CurrentBillingPeriodEndDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>(
                "current_billing_period_end_date"
            );
        }
        init { this._rawData.Set("current_billing_period_end_date", value); }
    }

    /// <summary>
    /// The start date of the current billing period. This is an inclusive timestamp;
    /// the instant returned is exactly the beginning of the billing period. Set to
    /// null if the subscription is not currently active.
    /// </summary>
    public required System::DateTimeOffset? CurrentBillingPeriodStartDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>(
                "current_billing_period_start_date"
            );
        }
        init { this._rawData.Set("current_billing_period_start_date", value); }
    }

    /// <summary>
    /// A customer is a buyer of your products, and the other party to the billing relationship.
    ///
    /// <para>In Orb, customers are assigned system generated identifiers automatically,
    /// but it's often desirable to have these match existing identifiers in your
    /// system. To avoid having to denormalize Orb ID information, you can pass in
    /// an `external_customer_id` with your own identifier. See [Customer ID Aliases](/events-and-metrics/customer-aliases)
    /// for further information about how these aliases work in Orb.</para>
    ///
    /// <para>In addition to having an identifier in your system, a customer may
    /// exist in a payment provider solution like Stripe. Use the `payment_provider_id`
    /// and the `payment_provider` enum field to express this mapping.</para>
    ///
    /// <para>A customer also has a timezone (from the standard [IANA timezone database](https://www.iana.org/time-zones)),
    /// which defaults to your account's timezone. See [Timezone localization](/essentials/timezones)
    /// for information on what this timezone parameter influences within Orb.</para>
    /// </summary>
    public required Customer Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Customer>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// Determines the default memo on this subscriptions' invoices. Note that if
    /// this is not provided, it is determined by the plan configuration.
    /// </summary>
    public required string? DefaultInvoiceMemo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("default_invoice_memo");
        }
        init { this._rawData.Set("default_invoice_memo", value); }
    }

    /// <summary>
    /// The discount intervals for this subscription sorted by the start_date. This
    /// field is deprecated in favor of `adjustment_intervals`.
    /// </summary>
    [System::Obsolete("deprecated")]
    public required IReadOnlyList<DiscountInterval> DiscountIntervals
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<DiscountInterval>>(
                "discount_intervals"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<DiscountInterval>>(
                "discount_intervals",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The date Orb stops billing for this subscription.
    /// </summary>
    public required System::DateTimeOffset? EndDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("end_date");
        }
        init { this._rawData.Set("end_date", value); }
    }

    public required IReadOnlyList<FixedFeeQuantityScheduleEntry> FixedFeeQuantitySchedule
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<FixedFeeQuantityScheduleEntry>>(
                "fixed_fee_quantity_schedule"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<FixedFeeQuantityScheduleEntry>>(
                "fixed_fee_quantity_schedule",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string? InvoicingThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoicing_threshold");
        }
        init { this._rawData.Set("invoicing_threshold", value); }
    }

    /// <summary>
    /// The maximum intervals for this subscription sorted by the start_date. This
    /// field is deprecated in favor of `adjustment_intervals`.
    /// </summary>
    [System::Obsolete("deprecated")]
    public required IReadOnlyList<MaximumInterval> MaximumIntervals
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MaximumInterval>>(
                "maximum_intervals"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<MaximumInterval>>(
                "maximum_intervals",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// User specified key-value pairs for the resource. If not present, this defaults
    /// to an empty dictionary. Individual keys can be removed by setting the value
    /// to `null`, and the entire metadata mapping can be cleared by setting `metadata`
    /// to `null`.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, string>>("metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The minimum intervals for this subscription sorted by the start_date. This
    /// field is deprecated in favor of `adjustment_intervals`.
    /// </summary>
    [System::Obsolete("deprecated")]
    public required IReadOnlyList<MinimumInterval> MinimumIntervals
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MinimumInterval>>(
                "minimum_intervals"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<MinimumInterval>>(
                "minimum_intervals",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The name of the subscription.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The number of days until subscription invoices are due, counting the start
    /// date set by the account's [due date calculation method](/invoicing/payments#configuring-net-terms-and-collection-behavior)
    /// as day 1. A value of `0` here represents that the invoice is due on issue,
    /// whereas a value of `30` represents that the customer has a month to pay the invoice.
    /// </summary>
    public required long NetTerms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("net_terms");
        }
        init { this._rawData.Set("net_terms", value); }
    }

    /// <summary>
    /// A pending subscription change if one exists on this subscription.
    /// </summary>
    public required SubscriptionChangeMinified? PendingSubscriptionChange
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionChangeMinified>(
                "pending_subscription_change"
            );
        }
        init { this._rawData.Set("pending_subscription_change", value); }
    }

    /// <summary>
    /// The [Plan](/core-concepts#plan-and-price) resource represents a plan that
    /// can be subscribed to by a customer. Plans define the billing behavior of
    /// the subscription. You can see more about how to configure prices in the [Price resource](/reference/price).
    /// </summary>
    public required Plans::Plan? Plan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Plans::Plan>("plan");
        }
        init { this._rawData.Set("plan", value); }
    }

    /// <summary>
    /// The price intervals for this subscription.
    /// </summary>
    public required IReadOnlyList<PriceInterval> PriceIntervals
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<PriceInterval>>("price_intervals");
        }
        init
        {
            this._rawData.Set<ImmutableArray<PriceInterval>>(
                "price_intervals",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required CouponRedemption? RedeemedCoupon
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<CouponRedemption>("redeemed_coupon");
        }
        init { this._rawData.Set("redeemed_coupon", value); }
    }

    /// <summary>
    /// The date Orb starts billing for this subscription.
    /// </summary>
    public required System::DateTimeOffset StartDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start_date");
        }
        init { this._rawData.Set("start_date", value); }
    }

    public required ApiEnum<string, SubscriptionStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, SubscriptionStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required SubscriptionTrialInfo TrialInfo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionTrialInfo>("trial_info");
        }
        init { this._rawData.Set("trial_info", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ActivePlanPhaseOrder;
        foreach (var item in this.AdjustmentIntervals)
        {
            item.Validate();
        }
        _ = this.AutoCollection;
        _ = this.AutoIssuance;
        this.BillingCycleAnchorConfiguration.Validate();
        _ = this.BillingCycleDay;
        _ = this.BillingEntityID;
        _ = this.CreatedAt;
        _ = this.CurrentBillingPeriodEndDate;
        _ = this.CurrentBillingPeriodStartDate;
        this.Customer.Validate();
        _ = this.DefaultInvoiceMemo;
        foreach (var item in this.DiscountIntervals)
        {
            item.Validate();
        }
        _ = this.EndDate;
        foreach (var item in this.FixedFeeQuantitySchedule)
        {
            item.Validate();
        }
        _ = this.InvoicingThreshold;
        foreach (var item in this.MaximumIntervals)
        {
            item.Validate();
        }
        _ = this.Metadata;
        foreach (var item in this.MinimumIntervals)
        {
            item.Validate();
        }
        _ = this.Name;
        _ = this.NetTerms;
        this.PendingSubscriptionChange?.Validate();
        this.Plan?.Validate();
        foreach (var item in this.PriceIntervals)
        {
            item.Validate();
        }
        this.RedeemedCoupon?.Validate();
        _ = this.StartDate;
        this.Status.Validate();
        this.TrialInfo.Validate();
    }

    [System::Obsolete(
        "Required properties are deprecated: discount_intervals, maximum_intervals, minimum_intervals"
    )]
    public Subscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [System::Obsolete(
        "Required properties are deprecated: discount_intervals, maximum_intervals, minimum_intervals"
    )]
    public Subscription(Subscription subscription)
        : base(subscription) { }
#pragma warning restore CS8618

    [System::Obsolete(
        "Required properties are deprecated: discount_intervals, maximum_intervals, minimum_intervals"
    )]
    public Subscription(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [System::Obsolete(
        "Required properties are deprecated: discount_intervals, maximum_intervals, minimum_intervals"
    )]
    [SetsRequiredMembers]
    Subscription(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionFromRaw.FromRawUnchecked"/>
    public static Subscription FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionFromRaw : IFromRawJson<Subscription>
{
    /// <inheritdoc/>
    public Subscription FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Subscription.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(DiscountIntervalConverter))]
public record class DiscountInterval : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public System::DateTimeOffset? EndDate
    {
        get
        {
            return Match<System::DateTimeOffset?>(
                amount: (x) => x.EndDate,
                percentage: (x) => x.EndDate,
                usage: (x) => x.EndDate,
                tieredPercentage: (x) => x.EndDate
            );
        }
    }

    public System::DateTimeOffset StartDate
    {
        get
        {
            return Match(
                amount: (x) => x.StartDate,
                percentage: (x) => x.StartDate,
                usage: (x) => x.StartDate,
                tieredPercentage: (x) => x.StartDate
            );
        }
    }

    public DiscountInterval(AmountDiscountInterval value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DiscountInterval(PercentageDiscountInterval value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DiscountInterval(UsageDiscountInterval value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DiscountInterval(TieredPercentage value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DiscountInterval(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AmountDiscountInterval"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAmount(out var value)) {
    ///     // `value` is of type `AmountDiscountInterval`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAmount([NotNullWhen(true)] out AmountDiscountInterval? value)
    {
        value = this.Value as AmountDiscountInterval;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PercentageDiscountInterval"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPercentage(out var value)) {
    ///     // `value` is of type `PercentageDiscountInterval`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPercentage([NotNullWhen(true)] out PercentageDiscountInterval? value)
    {
        value = this.Value as PercentageDiscountInterval;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UsageDiscountInterval"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUsage(out var value)) {
    ///     // `value` is of type `UsageDiscountInterval`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUsage([NotNullWhen(true)] out UsageDiscountInterval? value)
    {
        value = this.Value as UsageDiscountInterval;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TieredPercentage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTieredPercentage(out var value)) {
    ///     // `value` is of type `TieredPercentage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTieredPercentage([NotNullWhen(true)] out TieredPercentage? value)
    {
        value = this.Value as TieredPercentage;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (AmountDiscountInterval value) =&gt; {...},
    ///     (PercentageDiscountInterval value) =&gt; {...},
    ///     (UsageDiscountInterval value) =&gt; {...},
    ///     (TieredPercentage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<AmountDiscountInterval> amount,
        System::Action<PercentageDiscountInterval> percentage,
        System::Action<UsageDiscountInterval> usage,
        System::Action<TieredPercentage> tieredPercentage
    )
    {
        switch (this.Value)
        {
            case AmountDiscountInterval value:
                amount(value);
                break;
            case PercentageDiscountInterval value:
                percentage(value);
                break;
            case UsageDiscountInterval value:
                usage(value);
                break;
            case TieredPercentage value:
                tieredPercentage(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of DiscountInterval"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (AmountDiscountInterval value) =&gt; {...},
    ///     (PercentageDiscountInterval value) =&gt; {...},
    ///     (UsageDiscountInterval value) =&gt; {...},
    ///     (TieredPercentage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<AmountDiscountInterval, T> amount,
        System::Func<PercentageDiscountInterval, T> percentage,
        System::Func<UsageDiscountInterval, T> usage,
        System::Func<TieredPercentage, T> tieredPercentage
    )
    {
        return this.Value switch
        {
            AmountDiscountInterval value => amount(value),
            PercentageDiscountInterval value => percentage(value),
            UsageDiscountInterval value => usage(value),
            TieredPercentage value => tieredPercentage(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of DiscountInterval"
            ),
        };
    }

    public static implicit operator DiscountInterval(AmountDiscountInterval value) => new(value);

    public static implicit operator DiscountInterval(PercentageDiscountInterval value) =>
        new(value);

    public static implicit operator DiscountInterval(UsageDiscountInterval value) => new(value);

    public static implicit operator DiscountInterval(TieredPercentage value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="OrbInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new OrbInvalidDataException("Data did not match any variant of DiscountInterval");
        }
        this.Switch(
            (amount) => amount.Validate(),
            (percentage) => percentage.Validate(),
            (usage) => usage.Validate(),
            (tieredPercentage) => tieredPercentage.Validate()
        );
    }

    public virtual bool Equals(DiscountInterval? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            AmountDiscountInterval _ => 0,
            PercentageDiscountInterval _ => 1,
            UsageDiscountInterval _ => 2,
            TieredPercentage _ => 3,
            _ => -1,
        };
    }
}

sealed class DiscountIntervalConverter : JsonConverter<DiscountInterval>
{
    public override DiscountInterval? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? discountType;
        try
        {
            discountType = element.GetProperty("discount_type").GetString();
        }
        catch
        {
            discountType = null;
        }

        switch (discountType)
        {
            case "amount":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AmountDiscountInterval>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "percentage":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PercentageDiscountInterval>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "usage":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UsageDiscountInterval>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "tiered_percentage":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<TieredPercentage>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new DiscountInterval(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        DiscountInterval value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<TieredPercentage, TieredPercentageFromRaw>))]
public sealed record class TieredPercentage : JsonModel
{
    /// <summary>
    /// The price interval ids that this discount interval applies to.
    /// </summary>
    public required IReadOnlyList<string> AppliesToPriceIntervalIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>(
                "applies_to_price_interval_ids"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "applies_to_price_interval_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public JsonElement DiscountType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("discount_type");
        }
        init { this._rawData.Set("discount_type", value); }
    }

    /// <summary>
    /// The end date of the discount interval.
    /// </summary>
    public required System::DateTimeOffset? EndDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("end_date");
        }
        init { this._rawData.Set("end_date", value); }
    }

    /// <summary>
    /// The filters that determine which prices this discount interval applies to.
    /// </summary>
    public required IReadOnlyList<TieredPercentageFilter> Filters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<TieredPercentageFilter>>(
                "filters"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<TieredPercentageFilter>>(
                "filters",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The start date of the discount interval.
    /// </summary>
    public required System::DateTimeOffset StartDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("start_date");
        }
        init { this._rawData.Set("start_date", value); }
    }

    /// <summary>
    /// Only available if discount_type is `tiered_percentage`. The ordered, contiguous
    /// bands of cumulative eligible spend, each discounted at its own percentage.
    /// </summary>
    public required IReadOnlyList<TieredPercentageTier> Tiers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<TieredPercentageTier>>("tiers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TieredPercentageTier>>(
                "tiers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AppliesToPriceIntervalIds;
        if (
            !JsonElement.DeepEquals(
                this.DiscountType,
                JsonSerializer.SerializeToElement("tiered_percentage")
            )
        )
        {
            throw new OrbInvalidDataException("Invalid value given for constant");
        }
        _ = this.EndDate;
        foreach (var item in this.Filters)
        {
            item.Validate();
        }
        _ = this.StartDate;
        foreach (var item in this.Tiers)
        {
            item.Validate();
        }
    }

    public TieredPercentage()
    {
        this.DiscountType = JsonSerializer.SerializeToElement("tiered_percentage");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TieredPercentage(TieredPercentage tieredPercentage)
        : base(tieredPercentage) { }
#pragma warning restore CS8618

    public TieredPercentage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.DiscountType = JsonSerializer.SerializeToElement("tiered_percentage");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TieredPercentage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TieredPercentageFromRaw.FromRawUnchecked"/>
    public static TieredPercentage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TieredPercentageFromRaw : IFromRawJson<TieredPercentage>
{
    /// <inheritdoc/>
    public TieredPercentage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TieredPercentage.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<TieredPercentageFilter, TieredPercentageFilterFromRaw>))]
public sealed record class TieredPercentageFilter : JsonModel
{
    /// <summary>
    /// The property of the price to filter on.
    /// </summary>
    public required ApiEnum<string, TieredPercentageFilterField> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TieredPercentageFilterField>>(
                "field"
            );
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Should prices that match the filter be included or excluded.
    /// </summary>
    public required ApiEnum<string, TieredPercentageFilterOperator> Operator
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TieredPercentageFilterOperator>>(
                "operator"
            );
        }
        init { this._rawData.Set("operator", value); }
    }

    /// <summary>
    /// The IDs or values that match this filter.
    /// </summary>
    public required IReadOnlyList<string> Values
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("values");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "values",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Field.Validate();
        this.Operator.Validate();
        _ = this.Values;
    }

    public TieredPercentageFilter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TieredPercentageFilter(TieredPercentageFilter tieredPercentageFilter)
        : base(tieredPercentageFilter) { }
#pragma warning restore CS8618

    public TieredPercentageFilter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TieredPercentageFilter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TieredPercentageFilterFromRaw.FromRawUnchecked"/>
    public static TieredPercentageFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TieredPercentageFilterFromRaw : IFromRawJson<TieredPercentageFilter>
{
    /// <inheritdoc/>
    public TieredPercentageFilter FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TieredPercentageFilter.FromRawUnchecked(rawData);
}

/// <summary>
/// The property of the price to filter on.
/// </summary>
[JsonConverter(typeof(TieredPercentageFilterFieldConverter))]
public enum TieredPercentageFilterField
{
    PriceID,
    ItemID,
    PriceType,
    Currency,
    PricingUnitID,
}

sealed class TieredPercentageFilterFieldConverter : JsonConverter<TieredPercentageFilterField>
{
    public override TieredPercentageFilterField Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "price_id" => TieredPercentageFilterField.PriceID,
            "item_id" => TieredPercentageFilterField.ItemID,
            "price_type" => TieredPercentageFilterField.PriceType,
            "currency" => TieredPercentageFilterField.Currency,
            "pricing_unit_id" => TieredPercentageFilterField.PricingUnitID,
            _ => (TieredPercentageFilterField)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TieredPercentageFilterField value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TieredPercentageFilterField.PriceID => "price_id",
                TieredPercentageFilterField.ItemID => "item_id",
                TieredPercentageFilterField.PriceType => "price_type",
                TieredPercentageFilterField.Currency => "currency",
                TieredPercentageFilterField.PricingUnitID => "pricing_unit_id",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Should prices that match the filter be included or excluded.
/// </summary>
[JsonConverter(typeof(TieredPercentageFilterOperatorConverter))]
public enum TieredPercentageFilterOperator
{
    Includes,
    Excludes,
}

sealed class TieredPercentageFilterOperatorConverter : JsonConverter<TieredPercentageFilterOperator>
{
    public override TieredPercentageFilterOperator Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "includes" => TieredPercentageFilterOperator.Includes,
            "excludes" => TieredPercentageFilterOperator.Excludes,
            _ => (TieredPercentageFilterOperator)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TieredPercentageFilterOperator value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TieredPercentageFilterOperator.Includes => "includes",
                TieredPercentageFilterOperator.Excludes => "excludes",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One band of a tiered percentage discount. Bounds are denominated in the discount's
/// currency. `lower_bound` is the exclusive start of the band and `upper_bound`
/// is the inclusive end; `upper_bound` is null only for the open-ended final tier.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TieredPercentageTier, TieredPercentageTierFromRaw>))]
public sealed record class TieredPercentageTier : JsonModel
{
    /// <summary>
    /// Exclusive lower bound of cumulative spend for this tier.
    /// </summary>
    public required double LowerBound
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("lower_bound");
        }
        init { this._rawData.Set("lower_bound", value); }
    }

    /// <summary>
    /// The percentage (between 0 and 1) discounted from spend that falls within
    /// this tier.
    /// </summary>
    public required double Percentage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("percentage");
        }
        init { this._rawData.Set("percentage", value); }
    }

    /// <summary>
    /// Inclusive upper bound of cumulative spend for this tier; null for the final
    /// open-ended tier.
    /// </summary>
    public double? UpperBound
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("upper_bound");
        }
        init { this._rawData.Set("upper_bound", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.LowerBound;
        _ = this.Percentage;
        _ = this.UpperBound;
    }

    public TieredPercentageTier() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TieredPercentageTier(TieredPercentageTier tieredPercentageTier)
        : base(tieredPercentageTier) { }
#pragma warning restore CS8618

    public TieredPercentageTier(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TieredPercentageTier(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TieredPercentageTierFromRaw.FromRawUnchecked"/>
    public static TieredPercentageTier FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TieredPercentageTierFromRaw : IFromRawJson<TieredPercentageTier>
{
    /// <inheritdoc/>
    public TieredPercentageTier FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TieredPercentageTier.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(SubscriptionStatusConverter))]
public enum SubscriptionStatus
{
    Active,
    Ended,
    Upcoming,
}

sealed class SubscriptionStatusConverter : JsonConverter<SubscriptionStatus>
{
    public override SubscriptionStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => SubscriptionStatus.Active,
            "ended" => SubscriptionStatus.Ended,
            "upcoming" => SubscriptionStatus.Upcoming,
            _ => (SubscriptionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionStatus.Active => "active",
                SubscriptionStatus.Ended => "ended",
                SubscriptionStatus.Upcoming => "upcoming",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
