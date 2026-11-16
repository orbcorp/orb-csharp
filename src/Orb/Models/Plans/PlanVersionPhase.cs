using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Plans;

[JsonConverter(typeof(JsonModelConverter<PlanVersionPhase, PlanVersionPhaseFromRaw>))]
public sealed record class PlanVersionPhase : JsonModel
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

    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// How many terms of length `duration_unit` this phase is active for. If null,
    /// this phase is evergreen and active indefinitely
    /// </summary>
    public required long? Duration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("duration");
        }
        init { this._rawData.Set("duration", value); }
    }

    public required ApiEnum<string, PlanVersionPhaseDurationUnit>? DurationUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PlanVersionPhaseDurationUnit>>(
                "duration_unit"
            );
        }
        init { this._rawData.Set("duration_unit", value); }
    }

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
    /// Determines the ordering of the phase in a plan's lifecycle. 1 = first phase.
    /// </summary>
    public required long Order
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("order");
        }
        init { this._rawData.Set("order", value); }
    }

    /// <summary>
    /// The IDs of the prices active in this phase.
    /// </summary>
    public required IReadOnlyList<string> PriceIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("price_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "price_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Description;
        _ = this.Duration;
        this.DurationUnit?.Validate();
        _ = this.Name;
        _ = this.Order;
        _ = this.PriceIds;
    }

    public PlanVersionPhase() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PlanVersionPhase(PlanVersionPhase planVersionPhase)
        : base(planVersionPhase) { }
#pragma warning restore CS8618

    public PlanVersionPhase(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PlanVersionPhase(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PlanVersionPhaseFromRaw.FromRawUnchecked"/>
    public static PlanVersionPhase FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PlanVersionPhaseFromRaw : IFromRawJson<PlanVersionPhase>
{
    /// <inheritdoc/>
    public PlanVersionPhase FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PlanVersionPhase.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(PlanVersionPhaseDurationUnitConverter))]
public enum PlanVersionPhaseDurationUnit
{
    Daily,
    Monthly,
    Quarterly,
    SemiAnnual,
    Annual,
}

sealed class PlanVersionPhaseDurationUnitConverter : JsonConverter<PlanVersionPhaseDurationUnit>
{
    public override PlanVersionPhaseDurationUnit Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "daily" => PlanVersionPhaseDurationUnit.Daily,
            "monthly" => PlanVersionPhaseDurationUnit.Monthly,
            "quarterly" => PlanVersionPhaseDurationUnit.Quarterly,
            "semi_annual" => PlanVersionPhaseDurationUnit.SemiAnnual,
            "annual" => PlanVersionPhaseDurationUnit.Annual,
            _ => (PlanVersionPhaseDurationUnit)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PlanVersionPhaseDurationUnit value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PlanVersionPhaseDurationUnit.Daily => "daily",
                PlanVersionPhaseDurationUnit.Monthly => "monthly",
                PlanVersionPhaseDurationUnit.Quarterly => "quarterly",
                PlanVersionPhaseDurationUnit.SemiAnnual => "semi_annual",
                PlanVersionPhaseDurationUnit.Annual => "annual",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
