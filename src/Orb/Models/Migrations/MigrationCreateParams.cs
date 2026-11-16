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

namespace Orb.Models.Migrations;

/// <summary>
/// This endpoint creates a migration of a plan's subscriptions to one of its versions.
/// With `included_subscription_ids` it migrates exactly those subscriptions; otherwise
/// it migrates the plan's subscriptions that match the filters. Each subscription
/// is migrated asynchronously; fetch the migration to follow its status.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class MigrationCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// When the migration takes effect: 'immediately', 'requested_date' on `effective_date`,
    /// 'start_of_term' or 'end_of_term' for the start or end of each subscription's
    /// current billing period, or 'start_of_invoice' or 'end_of_invoice' for the
    /// start of its current or next invoice.
    /// </summary>
    public required ApiEnum<string, EffectiveTime> EffectiveTime
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<ApiEnum<string, EffectiveTime>>(
                "effective_time"
            );
        }
        init { this._rawBodyData.Set("effective_time", value); }
    }

    /// <summary>
    /// The plan version to migrate subscriptions to. It can't be a draft version.
    /// </summary>
    public required long TargetPlanVersionNumber
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<long>("target_plan_version_number");
        }
        init { this._rawBodyData.Set("target_plan_version_number", value); }
    }

    /// <summary>
    /// When false, a subscription whose migration would void an issued invoice or
    /// create a credit note fails instead.
    /// </summary>
    public bool? AllowInvoiceCreditOrVoid
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("allow_invoice_credit_or_void");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("allow_invoice_credit_or_void", value);
        }
    }

    /// <summary>
    /// When true, an in-arrears price the migration ends mid-cycle bills its final
    /// line item on the next scheduled invoice instead of on its end date.
    /// </summary>
    public bool? CanDeferBilling
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("can_defer_billing");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("can_defer_billing", value);
        }
    }

    /// <summary>
    /// The date the migration takes effect, at midnight in each customer's timezone.
    /// Required when `effective_time` is `requested_date`, and not allowed otherwise.
    /// </summary>
    public string? EffectiveDate
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("effective_date");
        }
        init { this._rawBodyData.Set("effective_date", value); }
    }

    /// <summary>
    /// Leave these subscriptions out. Can't be combined with `included_subscription_ids`.
    /// </summary>
    public IReadOnlyList<string>? ExcludedSubscriptionIds
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>(
                "excluded_subscription_ids"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "excluded_subscription_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The external ID of the plan whose subscriptions to migrate.
    /// </summary>
    public string? ExternalPlanID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("external_plan_id");
        }
        init { this._rawBodyData.Set("external_plan_id", value); }
    }

    /// <summary>
    /// `true` migrates only subscriptions in a trial, `false` only subscriptions
    /// not in a trial.
    /// </summary>
    public bool? InTrial
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("in_trial");
        }
        init { this._rawBodyData.Set("in_trial", value); }
    }

    /// <summary>
    /// Migrate only these subscriptions. When set, the filters below are ignored.
    /// </summary>
    public IReadOnlyList<string>? IncludedSubscriptionIds
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>(
                "included_subscription_ids"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "included_subscription_ids",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The plan whose subscriptions to migrate. Exactly one of `plan_id` and `external_plan_id`
    /// is required.
    /// </summary>
    public string? PlanID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("plan_id");
        }
        init { this._rawBodyData.Set("plan_id", value); }
    }

    /// <summary>
    /// Migrate only subscriptions currently on these plan versions.
    /// </summary>
    public IReadOnlyList<long>? PlanVersionNumbers
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<long>>(
                "plan_version_numbers"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<long>?>(
                "plan_version_numbers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Why the migration was created.
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("reason");
        }
        init { this._rawBodyData.Set("reason", value); }
    }

    /// <summary>
    /// A new migration waits 5 minutes before it changes any subscriptions, so it
    /// can be canceled. When true, it starts right away instead.
    /// </summary>
    public bool? SkipGracePeriod
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("skip_grace_period");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("skip_grace_period", value);
        }
    }

    /// <summary>
    /// Migrate subscriptions with these statuses. Defaults to active subscriptions.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, Status>>? Statuses
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<ApiEnum<string, Status>>>(
                "statuses"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<ApiEnum<string, Status>>?>(
                "statuses",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public MigrationCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MigrationCreateParams(MigrationCreateParams migrationCreateParams)
        : base(migrationCreateParams)
    {
        this._rawBodyData = new(migrationCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public MigrationCreateParams(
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
    MigrationCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static MigrationCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(MigrationCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/migrations")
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
/// When the migration takes effect: 'immediately', 'requested_date' on `effective_date`,
/// 'start_of_term' or 'end_of_term' for the start or end of each subscription's
/// current billing period, or 'start_of_invoice' or 'end_of_invoice' for the start
/// of its current or next invoice.
/// </summary>
[JsonConverter(typeof(EffectiveTimeConverter))]
public enum EffectiveTime
{
    Immediately,
    RequestedDate,
    StartOfTerm,
    EndOfTerm,
    StartOfInvoice,
    EndOfInvoice,
}

sealed class EffectiveTimeConverter : JsonConverter<EffectiveTime>
{
    public override EffectiveTime Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "immediately" => EffectiveTime.Immediately,
            "requested_date" => EffectiveTime.RequestedDate,
            "start_of_term" => EffectiveTime.StartOfTerm,
            "end_of_term" => EffectiveTime.EndOfTerm,
            "start_of_invoice" => EffectiveTime.StartOfInvoice,
            "end_of_invoice" => EffectiveTime.EndOfInvoice,
            _ => (EffectiveTime)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        EffectiveTime value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                EffectiveTime.Immediately => "immediately",
                EffectiveTime.RequestedDate => "requested_date",
                EffectiveTime.StartOfTerm => "start_of_term",
                EffectiveTime.EndOfTerm => "end_of_term",
                EffectiveTime.StartOfInvoice => "start_of_invoice",
                EffectiveTime.EndOfInvoice => "end_of_invoice",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    Active,
    Upcoming,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => Status.Active,
            "upcoming" => Status.Upcoming,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.Active => "active",
                Status.Upcoming => "upcoming",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
