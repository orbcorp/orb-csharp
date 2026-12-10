using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.Credits.Ledger;

[JsonConverter(typeof(JsonModelConverter<DecrementLedgerEntry, DecrementLedgerEntryFromRaw>))]
public sealed record class DecrementLedgerEntry : JsonModel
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
    /// The dashboard user or API key that performed the ledger operation, discriminated
    /// by `type`. Null when Orb performed it, such as a scheduled credit allocation,
    /// usage deduction, expiration, top-up, or commitment true-up.
    /// </summary>
    public required DecrementLedgerEntryActor? Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<DecrementLedgerEntryActor>("actor");
        }
        init { this._rawData.Set("actor", value); }
    }

    public required double Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("amount");
        }
        init { this._rawData.Set("amount", value); }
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

    public required AffectedBlock CreditBlock
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<AffectedBlock>("credit_block");
        }
        init { this._rawData.Set("credit_block", value); }
    }

    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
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

    public required string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    public required double EndingBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("ending_balance");
        }
        init { this._rawData.Set("ending_balance", value); }
    }

    public required ApiEnum<string, DecrementLedgerEntryEntryStatus> EntryStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DecrementLedgerEntryEntryStatus>>(
                "entry_status"
            );
        }
        init { this._rawData.Set("entry_status", value); }
    }

    public required ApiEnum<string, DecrementLedgerEntryEntryType> EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DecrementLedgerEntryEntryType>>(
                "entry_type"
            );
        }
        init { this._rawData.Set("entry_type", value); }
    }

    public required long LedgerSequenceNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("ledger_sequence_number");
        }
        init { this._rawData.Set("ledger_sequence_number", value); }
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

    public required double StartingBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("starting_balance");
        }
        init { this._rawData.Set("starting_balance", value); }
    }

    /// <summary>
    /// This field is deprecated and will always be null. Decrements are not associated
    /// with individual events.
    /// </summary>
    [System::Obsolete("deprecated")]
    public string? EventID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("event_id");
        }
        init { this._rawData.Set("event_id", value); }
    }

    public string? InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public string? PriceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("price_id");
        }
        init { this._rawData.Set("price_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Actor?.Validate();
        _ = this.Amount;
        _ = this.CreatedAt;
        this.CreditBlock.Validate();
        _ = this.Currency;
        this.Customer.Validate();
        _ = this.Description;
        _ = this.EndingBalance;
        this.EntryStatus.Validate();
        this.EntryType.Validate();
        _ = this.LedgerSequenceNumber;
        _ = this.Metadata;
        _ = this.StartingBalance;
        _ = this.EventID;
        _ = this.InvoiceID;
        _ = this.PriceID;
    }

    public DecrementLedgerEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DecrementLedgerEntry(DecrementLedgerEntry decrementLedgerEntry)
        : base(decrementLedgerEntry) { }
#pragma warning restore CS8618

    public DecrementLedgerEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DecrementLedgerEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DecrementLedgerEntryFromRaw.FromRawUnchecked"/>
    public static DecrementLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DecrementLedgerEntryFromRaw : IFromRawJson<DecrementLedgerEntry>
{
    /// <inheritdoc/>
    public DecrementLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DecrementLedgerEntry.FromRawUnchecked(rawData);
}

/// <summary>
/// The dashboard user or API key that performed the ledger operation, discriminated
/// by `type`. Null when Orb performed it, such as a scheduled credit allocation,
/// usage deduction, expiration, top-up, or commitment true-up.
/// </summary>
[JsonConverter(typeof(DecrementLedgerEntryActorConverter))]
public record class DecrementLedgerEntryActor : ModelBase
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

    public string ID
    {
        get { return Match(ledgerEntryUser: (x) => x.ID, ledgerEntryApiKey: (x) => x.ID); }
    }

    public string? Name
    {
        get
        {
            return Match<string?>(ledgerEntryUser: (x) => x.Name, ledgerEntryApiKey: (x) => x.Name);
        }
    }

    public DecrementLedgerEntryActor(
        DecrementLedgerEntryActorLedgerEntryUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public DecrementLedgerEntryActor(
        DecrementLedgerEntryActorLedgerEntryApiKeyActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public DecrementLedgerEntryActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DecrementLedgerEntryActorLedgerEntryUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryUser(out var value)) {
    ///     // `value` is of type `DecrementLedgerEntryActorLedgerEntryUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryUser(
        [NotNullWhen(true)] out DecrementLedgerEntryActorLedgerEntryUserActor? value
    )
    {
        value = this.Value as DecrementLedgerEntryActorLedgerEntryUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DecrementLedgerEntryActorLedgerEntryApiKeyActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryApiKey(out var value)) {
    ///     // `value` is of type `DecrementLedgerEntryActorLedgerEntryApiKeyActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryApiKey(
        [NotNullWhen(true)] out DecrementLedgerEntryActorLedgerEntryApiKeyActor? value
    )
    {
        value = this.Value as DecrementLedgerEntryActorLedgerEntryApiKeyActor;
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
    ///     (DecrementLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (DecrementLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<DecrementLedgerEntryActorLedgerEntryUserActor> ledgerEntryUser,
        System::Action<DecrementLedgerEntryActorLedgerEntryApiKeyActor> ledgerEntryApiKey
    )
    {
        switch (this.Value)
        {
            case DecrementLedgerEntryActorLedgerEntryUserActor value:
                ledgerEntryUser(value);
                break;
            case DecrementLedgerEntryActorLedgerEntryApiKeyActor value:
                ledgerEntryApiKey(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of DecrementLedgerEntryActor"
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
    ///     (DecrementLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (DecrementLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<DecrementLedgerEntryActorLedgerEntryUserActor, T> ledgerEntryUser,
        System::Func<DecrementLedgerEntryActorLedgerEntryApiKeyActor, T> ledgerEntryApiKey
    )
    {
        return this.Value switch
        {
            DecrementLedgerEntryActorLedgerEntryUserActor value => ledgerEntryUser(value),
            DecrementLedgerEntryActorLedgerEntryApiKeyActor value => ledgerEntryApiKey(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of DecrementLedgerEntryActor"
            ),
        };
    }

    public static implicit operator DecrementLedgerEntryActor(
        DecrementLedgerEntryActorLedgerEntryUserActor value
    ) => new(value);

    public static implicit operator DecrementLedgerEntryActor(
        DecrementLedgerEntryActorLedgerEntryApiKeyActor value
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
                "Data did not match any variant of DecrementLedgerEntryActor"
            );
        }
        this.Switch(
            (ledgerEntryUser) => ledgerEntryUser.Validate(),
            (ledgerEntryApiKey) => ledgerEntryApiKey.Validate()
        );
    }

    public virtual bool Equals(DecrementLedgerEntryActor? other) =>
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
            DecrementLedgerEntryActorLedgerEntryUserActor _ => 0,
            DecrementLedgerEntryActorLedgerEntryApiKeyActor _ => 1,
            _ => -1,
        };
    }
}

sealed class DecrementLedgerEntryActorConverter : JsonConverter<DecrementLedgerEntryActor?>
{
    public override DecrementLedgerEntryActor? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<DecrementLedgerEntryActorLedgerEntryUserActor>(
                    element,
                    options
                );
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
            var deserialized =
                JsonSerializer.Deserialize<DecrementLedgerEntryActorLedgerEntryApiKeyActor>(
                    element,
                    options
                );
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

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        DecrementLedgerEntryActor? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        DecrementLedgerEntryActorLedgerEntryUserActor,
        DecrementLedgerEntryActorLedgerEntryUserActorFromRaw
    >)
)]
public sealed record class DecrementLedgerEntryActorLedgerEntryUserActor : JsonModel
{
    /// <summary>
    /// The ID of the dashboard user.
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
    /// The user's email address. Null when the action was taken by Orb support or
    /// no email is on record.
    /// </summary>
    public required string? Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    /// <summary>
    /// The user's name, or `Orb Support` when the action was taken by Orb support.
    /// </summary>
    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required ApiEnum<string, DecrementLedgerEntryActorLedgerEntryUserActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DecrementLedgerEntryActorLedgerEntryUserActorType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Email;
        _ = this.Name;
        this.Type.Validate();
    }

    public DecrementLedgerEntryActorLedgerEntryUserActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DecrementLedgerEntryActorLedgerEntryUserActor(
        DecrementLedgerEntryActorLedgerEntryUserActor decrementLedgerEntryActorLedgerEntryUserActor
    )
        : base(decrementLedgerEntryActorLedgerEntryUserActor) { }
#pragma warning restore CS8618

    public DecrementLedgerEntryActorLedgerEntryUserActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DecrementLedgerEntryActorLedgerEntryUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DecrementLedgerEntryActorLedgerEntryUserActorFromRaw.FromRawUnchecked"/>
    public static DecrementLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DecrementLedgerEntryActorLedgerEntryUserActorFromRaw
    : IFromRawJson<DecrementLedgerEntryActorLedgerEntryUserActor>
{
    /// <inheritdoc/>
    public DecrementLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DecrementLedgerEntryActorLedgerEntryUserActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(DecrementLedgerEntryActorLedgerEntryUserActorTypeConverter))]
public enum DecrementLedgerEntryActorLedgerEntryUserActorType
{
    User,
}

sealed class DecrementLedgerEntryActorLedgerEntryUserActorTypeConverter
    : JsonConverter<DecrementLedgerEntryActorLedgerEntryUserActorType>
{
    public override DecrementLedgerEntryActorLedgerEntryUserActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user" => DecrementLedgerEntryActorLedgerEntryUserActorType.User,
            _ => (DecrementLedgerEntryActorLedgerEntryUserActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DecrementLedgerEntryActorLedgerEntryUserActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DecrementLedgerEntryActorLedgerEntryUserActorType.User => "user",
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
        DecrementLedgerEntryActorLedgerEntryApiKeyActor,
        DecrementLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    >)
)]
public sealed record class DecrementLedgerEntryActorLedgerEntryApiKeyActor : JsonModel
{
    /// <summary>
    /// The ID of the API key.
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
    /// The name given to the API key. Unchanged if the key has since been revoked.
    /// </summary>
    public required string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required ApiEnum<string, DecrementLedgerEntryActorLedgerEntryApiKeyActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DecrementLedgerEntryActorLedgerEntryApiKeyActorType>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Name;
        this.Type.Validate();
    }

    public DecrementLedgerEntryActorLedgerEntryApiKeyActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DecrementLedgerEntryActorLedgerEntryApiKeyActor(
        DecrementLedgerEntryActorLedgerEntryApiKeyActor decrementLedgerEntryActorLedgerEntryApiKeyActor
    )
        : base(decrementLedgerEntryActorLedgerEntryApiKeyActor) { }
#pragma warning restore CS8618

    public DecrementLedgerEntryActorLedgerEntryApiKeyActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DecrementLedgerEntryActorLedgerEntryApiKeyActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DecrementLedgerEntryActorLedgerEntryApiKeyActorFromRaw.FromRawUnchecked"/>
    public static DecrementLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DecrementLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    : IFromRawJson<DecrementLedgerEntryActorLedgerEntryApiKeyActor>
{
    /// <inheritdoc/>
    public DecrementLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DecrementLedgerEntryActorLedgerEntryApiKeyActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(DecrementLedgerEntryActorLedgerEntryApiKeyActorTypeConverter))]
public enum DecrementLedgerEntryActorLedgerEntryApiKeyActorType
{
    ApiKey,
}

sealed class DecrementLedgerEntryActorLedgerEntryApiKeyActorTypeConverter
    : JsonConverter<DecrementLedgerEntryActorLedgerEntryApiKeyActorType>
{
    public override DecrementLedgerEntryActorLedgerEntryApiKeyActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "api_key" => DecrementLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            _ => (DecrementLedgerEntryActorLedgerEntryApiKeyActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DecrementLedgerEntryActorLedgerEntryApiKeyActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DecrementLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey => "api_key",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(DecrementLedgerEntryEntryStatusConverter))]
public enum DecrementLedgerEntryEntryStatus
{
    Committed,
    Pending,
}

sealed class DecrementLedgerEntryEntryStatusConverter
    : JsonConverter<DecrementLedgerEntryEntryStatus>
{
    public override DecrementLedgerEntryEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "committed" => DecrementLedgerEntryEntryStatus.Committed,
            "pending" => DecrementLedgerEntryEntryStatus.Pending,
            _ => (DecrementLedgerEntryEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DecrementLedgerEntryEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DecrementLedgerEntryEntryStatus.Committed => "committed",
                DecrementLedgerEntryEntryStatus.Pending => "pending",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(DecrementLedgerEntryEntryTypeConverter))]
public enum DecrementLedgerEntryEntryType
{
    Decrement,
}

sealed class DecrementLedgerEntryEntryTypeConverter : JsonConverter<DecrementLedgerEntryEntryType>
{
    public override DecrementLedgerEntryEntryType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "decrement" => DecrementLedgerEntryEntryType.Decrement,
            _ => (DecrementLedgerEntryEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DecrementLedgerEntryEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DecrementLedgerEntryEntryType.Decrement => "decrement",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
