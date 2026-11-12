using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Migrations;

[JsonConverter(typeof(JsonModelConverter<MigrationSubscription, MigrationSubscriptionFromRaw>))]
public sealed record class MigrationSubscription : JsonModel
{
    public required CustomerMinified Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerMinified>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// When the subscription is migrated to the target plan version. Null unless
    /// the status is 'scheduled' or 'completed'.
    /// </summary>
    public required System::DateTimeOffset? EffectiveDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("effective_date");
        }
        init { this._rawData.Set("effective_date", value); }
    }

    /// <summary>
    /// Why the subscription could not be migrated. Null unless the status is 'failed'.
    /// </summary>
    public required string? FailureReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("failure_reason");
        }
        init { this._rawData.Set("failure_reason", value); }
    }

    /// <summary>
    /// The subscription's status in the migration: 'scheduling' until the migration
    /// has processed it, 'scheduled' when it will be migrated to the target version
    /// at `effective_date`, 'completed' once it has been migrated, 'skipped' when
    /// the migration left it unchanged, or 'failed' when it could not be migrated
    /// (see `failure_reason`).
    /// </summary>
    public required ApiEnum<string, MigrationSubscriptionStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, MigrationSubscriptionStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The ID of the subscription.
    /// </summary>
    public required string SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Customer.Validate();
        _ = this.EffectiveDate;
        _ = this.FailureReason;
        this.Status.Validate();
        _ = this.SubscriptionID;
    }

    public MigrationSubscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MigrationSubscription(MigrationSubscription migrationSubscription)
        : base(migrationSubscription) { }
#pragma warning restore CS8618

    public MigrationSubscription(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MigrationSubscription(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MigrationSubscriptionFromRaw.FromRawUnchecked"/>
    public static MigrationSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MigrationSubscriptionFromRaw : IFromRawJson<MigrationSubscription>
{
    /// <inheritdoc/>
    public MigrationSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MigrationSubscription.FromRawUnchecked(rawData);
}

/// <summary>
/// The subscription's status in the migration: 'scheduling' until the migration
/// has processed it, 'scheduled' when it will be migrated to the target version at
/// `effective_date`, 'completed' once it has been migrated, 'skipped' when the migration
/// left it unchanged, or 'failed' when it could not be migrated (see `failure_reason`).
/// </summary>
[JsonConverter(typeof(MigrationSubscriptionStatusConverter))]
public enum MigrationSubscriptionStatus
{
    Scheduling,
    Scheduled,
    Completed,
    Skipped,
    Failed,
}

sealed class MigrationSubscriptionStatusConverter : JsonConverter<MigrationSubscriptionStatus>
{
    public override MigrationSubscriptionStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "scheduling" => MigrationSubscriptionStatus.Scheduling,
            "scheduled" => MigrationSubscriptionStatus.Scheduled,
            "completed" => MigrationSubscriptionStatus.Completed,
            "skipped" => MigrationSubscriptionStatus.Skipped,
            "failed" => MigrationSubscriptionStatus.Failed,
            _ => (MigrationSubscriptionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MigrationSubscriptionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MigrationSubscriptionStatus.Scheduling => "scheduling",
                MigrationSubscriptionStatus.Scheduled => "scheduled",
                MigrationSubscriptionStatus.Completed => "completed",
                MigrationSubscriptionStatus.Skipped => "skipped",
                MigrationSubscriptionStatus.Failed => "failed",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
