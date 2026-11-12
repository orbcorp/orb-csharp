using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Migrations;

/// <summary>
/// A migration moves a plan's subscriptions onto one of the plan's versions. Each
/// subscription is migrated asynchronously, either immediately or at a scheduled
/// time, and the migration reports its overall status as it progresses.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<MigrationRetrieveResponse, MigrationRetrieveResponseFromRaw>)
)]
public sealed record class MigrationRetrieveResponse : JsonModel
{
    /// <summary>
    /// Unique identifier for this plan version change.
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
    /// When the migration takes effect. Can be a specific date/time, 'start_of_term'
    /// or 'end_of_term' when scheduled to be at the start or end of the current billing
    /// period, or 'start_of_invoice' or 'end_of_invoice' when scheduled to be at
    /// the start of the current or next invoice.
    /// </summary>
    public required MigrationRetrieveResponseEffectiveTime? EffectiveTime
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MigrationRetrieveResponseEffectiveTime>(
                "effective_time"
            );
        }
        init { this._rawData.Set("effective_time", value); }
    }

    /// <summary>
    /// When the migration completed or was canceled, or null if it is still in progress.
    /// </summary>
    public required System::DateTimeOffset? EndedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("ended_at");
        }
        init { this._rawData.Set("ended_at", value); }
    }

    /// <summary>
    /// The ID of the plan being migrated.
    /// </summary>
    public required string PlanID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("plan_id");
        }
        init { this._rawData.Set("plan_id", value); }
    }

    /// <summary>
    /// When Orb began migrating the plan's subscriptions. Null if the migration has
    /// not begun, or was canceled before it began.
    /// </summary>
    public required System::DateTimeOffset? StartedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("started_at");
        }
        init { this._rawData.Set("started_at", value); }
    }

    /// <summary>
    /// Current status of the migration: 'not_started', 'in_progress', 'completed',
    /// 'action_needed', or 'canceled'.
    /// </summary>
    public required ApiEnum<string, MigrationRetrieveResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, MigrationRetrieveResponseStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The plan version subscriptions are migrated to.
    /// </summary>
    public required long TargetPlanVersionNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("target_plan_version_number");
        }
        init { this._rawData.Set("target_plan_version_number", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.EffectiveTime?.Validate();
        _ = this.EndedAt;
        _ = this.PlanID;
        _ = this.StartedAt;
        this.Status.Validate();
        _ = this.TargetPlanVersionNumber;
    }

    public MigrationRetrieveResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MigrationRetrieveResponse(MigrationRetrieveResponse migrationRetrieveResponse)
        : base(migrationRetrieveResponse) { }
#pragma warning restore CS8618

    public MigrationRetrieveResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MigrationRetrieveResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MigrationRetrieveResponseFromRaw.FromRawUnchecked"/>
    public static MigrationRetrieveResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MigrationRetrieveResponseFromRaw : IFromRawJson<MigrationRetrieveResponse>
{
    /// <inheritdoc/>
    public MigrationRetrieveResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => MigrationRetrieveResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// When the migration takes effect. Can be a specific date/time, 'start_of_term'
/// or 'end_of_term' when scheduled to be at the start or end of the current billing
/// period, or 'start_of_invoice' or 'end_of_invoice' when scheduled to be at the
/// start of the current or next invoice.
/// </summary>
[JsonConverter(typeof(MigrationRetrieveResponseEffectiveTimeConverter))]
public record class MigrationRetrieveResponseEffectiveTime : ModelBase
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

    public MigrationRetrieveResponseEffectiveTime(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public MigrationRetrieveResponseEffectiveTime(
        System::DateTimeOffset value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public MigrationRetrieveResponseEffectiveTime(
        ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public MigrationRetrieveResponseEffectiveTime(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="System::DateTimeOffset"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDateTimeOffset(out var value)) {
    ///     // `value` is of type `System::DateTimeOffset`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDateTimeOffset([NotNullWhen(true)] out System::DateTimeOffset? value)
    {
        value = this.Value as System::DateTimeOffset?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ApiEnum{TRaw, TEnum}"/> with a <c>TRaw</c> of <c>string</c> and a <c>TEnum</c> of MigrationRetrieveResponseEffectiveTimeUnionMember2>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMigrationRetrieveResponseEffectiveTimeUnionMember2(out var value)) {
    ///     // `value` is of type `ApiEnum&lt;string, MigrationRetrieveResponseEffectiveTimeUnionMember2&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMigrationRetrieveResponseEffectiveTimeUnionMember2(
        [NotNullWhen(true)]
            out ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>? value
    )
    {
        value = this.Value as ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>;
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
    ///     (string value) =&gt; {...},
    ///     (System::DateTimeOffset value) =&gt; {...},
    ///     (ApiEnum&lt;string, MigrationRetrieveResponseEffectiveTimeUnionMember2&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<string> @string,
        System::Action<System::DateTimeOffset> @dateTimeOffset,
        System::Action<
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>
        > migrationRetrieveResponseEffectiveTimeUnionMember2
    )
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case System::DateTimeOffset value:
                @dateTimeOffset(value);
                break;
            case ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> value:
                migrationRetrieveResponseEffectiveTimeUnionMember2(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of MigrationRetrieveResponseEffectiveTime"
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
    ///     (string value) =&gt; {...},
    ///     (System::DateTimeOffset value) =&gt; {...},
    ///     (ApiEnum&lt;string, MigrationRetrieveResponseEffectiveTimeUnionMember2&gt; value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<string, T> @string,
        System::Func<System::DateTimeOffset, T> @dateTimeOffset,
        System::Func<
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>,
            T
        > migrationRetrieveResponseEffectiveTimeUnionMember2
    )
    {
        return this.Value switch
        {
            string value => @string(value),
            System::DateTimeOffset value => @dateTimeOffset(value),
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> value =>
                migrationRetrieveResponseEffectiveTimeUnionMember2(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of MigrationRetrieveResponseEffectiveTime"
            ),
        };
    }

    public static implicit operator MigrationRetrieveResponseEffectiveTime(string value) =>
        new(value);

    public static implicit operator MigrationRetrieveResponseEffectiveTime(
        System::DateTimeOffset value
    ) => new(value);

    public static implicit operator MigrationRetrieveResponseEffectiveTime(
        ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> value
    ) => new(value);

    public static implicit operator MigrationRetrieveResponseEffectiveTime(
        MigrationRetrieveResponseEffectiveTimeUnionMember2 value
    ) => new(value);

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
            throw new OrbInvalidDataException(
                "Data did not match any variant of MigrationRetrieveResponseEffectiveTime"
            );
        }
        this.Switch(
            (_) => { },
            (_) => { },
            (migrationRetrieveResponseEffectiveTimeUnionMember2) =>
                migrationRetrieveResponseEffectiveTimeUnionMember2.Validate()
        );
    }

    public virtual bool Equals(MigrationRetrieveResponseEffectiveTime? other) =>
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
            string _ => 0,
            System::DateTimeOffset _ => 1,
            ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2> _ => 2,
            _ => -1,
        };
    }
}

sealed class MigrationRetrieveResponseEffectiveTimeConverter
    : JsonConverter<MigrationRetrieveResponseEffectiveTime?>
{
    public override MigrationRetrieveResponseEffectiveTime? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<
                ApiEnum<string, MigrationRetrieveResponseEffectiveTimeUnionMember2>
            >(element, options);
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (
                deserialized != null
                && !(deserialized.Contains("T") || deserialized.Contains("t"))
                && !deserialized.Contains(":")
            )
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        try
        {
            if (
                element.ValueKind == JsonValueKind.String
                && element.GetString() is string rawString
                && (rawString.Contains("T") || rawString.Contains("t"))
            )
            {
                return new(
                    JsonSerializer.Deserialize<System::DateTimeOffset>(element, options),
                    element
                );
            }
        }
        catch (System::Exception e) when (e is JsonException || e is OrbInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        MigrationRetrieveResponseEffectiveTime? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(typeof(MigrationRetrieveResponseEffectiveTimeUnionMember2Converter))]
public enum MigrationRetrieveResponseEffectiveTimeUnionMember2
{
    StartOfTerm,
    EndOfTerm,
    StartOfInvoice,
    EndOfInvoice,
}

sealed class MigrationRetrieveResponseEffectiveTimeUnionMember2Converter
    : JsonConverter<MigrationRetrieveResponseEffectiveTimeUnionMember2>
{
    public override MigrationRetrieveResponseEffectiveTimeUnionMember2 Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "start_of_term" => MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm,
            "end_of_term" => MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfTerm,
            "start_of_invoice" => MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfInvoice,
            "end_of_invoice" => MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfInvoice,
            _ => (MigrationRetrieveResponseEffectiveTimeUnionMember2)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MigrationRetrieveResponseEffectiveTimeUnionMember2 value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfTerm => "start_of_term",
                MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfTerm => "end_of_term",
                MigrationRetrieveResponseEffectiveTimeUnionMember2.StartOfInvoice =>
                    "start_of_invoice",
                MigrationRetrieveResponseEffectiveTimeUnionMember2.EndOfInvoice => "end_of_invoice",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Current status of the migration: 'not_started', 'in_progress', 'completed', 'action_needed',
/// or 'canceled'.
/// </summary>
[JsonConverter(typeof(MigrationRetrieveResponseStatusConverter))]
public enum MigrationRetrieveResponseStatus
{
    NotStarted,
    InProgress,
    Completed,
    ActionNeeded,
    Canceled,
}

sealed class MigrationRetrieveResponseStatusConverter
    : JsonConverter<MigrationRetrieveResponseStatus>
{
    public override MigrationRetrieveResponseStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "not_started" => MigrationRetrieveResponseStatus.NotStarted,
            "in_progress" => MigrationRetrieveResponseStatus.InProgress,
            "completed" => MigrationRetrieveResponseStatus.Completed,
            "action_needed" => MigrationRetrieveResponseStatus.ActionNeeded,
            "canceled" => MigrationRetrieveResponseStatus.Canceled,
            _ => (MigrationRetrieveResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        MigrationRetrieveResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                MigrationRetrieveResponseStatus.NotStarted => "not_started",
                MigrationRetrieveResponseStatus.InProgress => "in_progress",
                MigrationRetrieveResponseStatus.Completed => "completed",
                MigrationRetrieveResponseStatus.ActionNeeded => "action_needed",
                MigrationRetrieveResponseStatus.Canceled => "canceled",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
