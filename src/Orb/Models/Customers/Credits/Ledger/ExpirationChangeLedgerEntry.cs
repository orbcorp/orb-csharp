using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.Credits.Ledger;

[JsonConverter(
    typeof(JsonModelConverter<ExpirationChangeLedgerEntry, ExpirationChangeLedgerEntryFromRaw>)
)]
public sealed record class ExpirationChangeLedgerEntry : JsonModel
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
    public required ExpirationChangeLedgerEntryActor? Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ExpirationChangeLedgerEntryActor>("actor");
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

    public required ApiEnum<string, ExpirationChangeLedgerEntryEntryStatus> EntryStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ExpirationChangeLedgerEntryEntryStatus>
            >("entry_status");
        }
        init { this._rawData.Set("entry_status", value); }
    }

    public required ApiEnum<string, ExpirationChangeLedgerEntryEntryType> EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ExpirationChangeLedgerEntryEntryType>
            >("entry_type");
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

    public required System::DateTimeOffset? NewBlockExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("new_block_expiry_date");
        }
        init { this._rawData.Set("new_block_expiry_date", value); }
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
        _ = this.NewBlockExpiryDate;
        _ = this.StartingBalance;
    }

    public ExpirationChangeLedgerEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ExpirationChangeLedgerEntry(ExpirationChangeLedgerEntry expirationChangeLedgerEntry)
        : base(expirationChangeLedgerEntry) { }
#pragma warning restore CS8618

    public ExpirationChangeLedgerEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ExpirationChangeLedgerEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ExpirationChangeLedgerEntryFromRaw.FromRawUnchecked"/>
    public static ExpirationChangeLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ExpirationChangeLedgerEntryFromRaw : IFromRawJson<ExpirationChangeLedgerEntry>
{
    /// <inheritdoc/>
    public ExpirationChangeLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ExpirationChangeLedgerEntry.FromRawUnchecked(rawData);
}

/// <summary>
/// The dashboard user or API key that performed the ledger operation, discriminated
/// by `type`. Null when Orb performed it, such as a scheduled credit allocation,
/// usage deduction, expiration, top-up, or commitment true-up.
/// </summary>
[JsonConverter(typeof(ExpirationChangeLedgerEntryActorConverter))]
public record class ExpirationChangeLedgerEntryActor : ModelBase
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

    public ExpirationChangeLedgerEntryActor(
        ExpirationChangeLedgerEntryActorLedgerEntryUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ExpirationChangeLedgerEntryActor(
        ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ExpirationChangeLedgerEntryActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ExpirationChangeLedgerEntryActorLedgerEntryUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryUser(out var value)) {
    ///     // `value` is of type `ExpirationChangeLedgerEntryActorLedgerEntryUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryUser(
        [NotNullWhen(true)] out ExpirationChangeLedgerEntryActorLedgerEntryUserActor? value
    )
    {
        value = this.Value as ExpirationChangeLedgerEntryActorLedgerEntryUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryApiKey(out var value)) {
    ///     // `value` is of type `ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryApiKey(
        [NotNullWhen(true)] out ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor? value
    )
    {
        value = this.Value as ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor;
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
    ///     (ExpirationChangeLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ExpirationChangeLedgerEntryActorLedgerEntryUserActor> ledgerEntryUser,
        System::Action<ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor> ledgerEntryApiKey
    )
    {
        switch (this.Value)
        {
            case ExpirationChangeLedgerEntryActorLedgerEntryUserActor value:
                ledgerEntryUser(value);
                break;
            case ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor value:
                ledgerEntryApiKey(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of ExpirationChangeLedgerEntryActor"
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
    ///     (ExpirationChangeLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ExpirationChangeLedgerEntryActorLedgerEntryUserActor, T> ledgerEntryUser,
        System::Func<ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor, T> ledgerEntryApiKey
    )
    {
        return this.Value switch
        {
            ExpirationChangeLedgerEntryActorLedgerEntryUserActor value => ledgerEntryUser(value),
            ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor value => ledgerEntryApiKey(
                value
            ),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of ExpirationChangeLedgerEntryActor"
            ),
        };
    }

    public static implicit operator ExpirationChangeLedgerEntryActor(
        ExpirationChangeLedgerEntryActorLedgerEntryUserActor value
    ) => new(value);

    public static implicit operator ExpirationChangeLedgerEntryActor(
        ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor value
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
                "Data did not match any variant of ExpirationChangeLedgerEntryActor"
            );
        }
        this.Switch(
            (ledgerEntryUser) => ledgerEntryUser.Validate(),
            (ledgerEntryApiKey) => ledgerEntryApiKey.Validate()
        );
    }

    public virtual bool Equals(ExpirationChangeLedgerEntryActor? other) =>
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
            ExpirationChangeLedgerEntryActorLedgerEntryUserActor _ => 0,
            ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor _ => 1,
            _ => -1,
        };
    }
}

sealed class ExpirationChangeLedgerEntryActorConverter
    : JsonConverter<ExpirationChangeLedgerEntryActor?>
{
    public override ExpirationChangeLedgerEntryActor? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ExpirationChangeLedgerEntryActorLedgerEntryUserActor>(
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
                JsonSerializer.Deserialize<ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor>(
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
        ExpirationChangeLedgerEntryActor? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        ExpirationChangeLedgerEntryActorLedgerEntryUserActor,
        ExpirationChangeLedgerEntryActorLedgerEntryUserActorFromRaw
    >)
)]
public sealed record class ExpirationChangeLedgerEntryActorLedgerEntryUserActor : JsonModel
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

    public required ApiEnum<string, ExpirationChangeLedgerEntryActorLedgerEntryUserActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ExpirationChangeLedgerEntryActorLedgerEntryUserActorType>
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

    public ExpirationChangeLedgerEntryActorLedgerEntryUserActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ExpirationChangeLedgerEntryActorLedgerEntryUserActor(
        ExpirationChangeLedgerEntryActorLedgerEntryUserActor expirationChangeLedgerEntryActorLedgerEntryUserActor
    )
        : base(expirationChangeLedgerEntryActorLedgerEntryUserActor) { }
#pragma warning restore CS8618

    public ExpirationChangeLedgerEntryActorLedgerEntryUserActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ExpirationChangeLedgerEntryActorLedgerEntryUserActor(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ExpirationChangeLedgerEntryActorLedgerEntryUserActorFromRaw.FromRawUnchecked"/>
    public static ExpirationChangeLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ExpirationChangeLedgerEntryActorLedgerEntryUserActorFromRaw
    : IFromRawJson<ExpirationChangeLedgerEntryActorLedgerEntryUserActor>
{
    /// <inheritdoc/>
    public ExpirationChangeLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ExpirationChangeLedgerEntryActorLedgerEntryUserActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ExpirationChangeLedgerEntryActorLedgerEntryUserActorTypeConverter))]
public enum ExpirationChangeLedgerEntryActorLedgerEntryUserActorType
{
    User,
}

sealed class ExpirationChangeLedgerEntryActorLedgerEntryUserActorTypeConverter
    : JsonConverter<ExpirationChangeLedgerEntryActorLedgerEntryUserActorType>
{
    public override ExpirationChangeLedgerEntryActorLedgerEntryUserActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user" => ExpirationChangeLedgerEntryActorLedgerEntryUserActorType.User,
            _ => (ExpirationChangeLedgerEntryActorLedgerEntryUserActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ExpirationChangeLedgerEntryActorLedgerEntryUserActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ExpirationChangeLedgerEntryActorLedgerEntryUserActorType.User => "user",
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
        ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor,
        ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    >)
)]
public sealed record class ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor : JsonModel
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

    public required ApiEnum<string, ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType>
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

    public ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor(
        ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor expirationChangeLedgerEntryActorLedgerEntryApiKeyActor
    )
        : base(expirationChangeLedgerEntryActorLedgerEntryApiKeyActor) { }
#pragma warning restore CS8618

    public ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorFromRaw.FromRawUnchecked"/>
    public static ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    : IFromRawJson<ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor>
{
    /// <inheritdoc/>
    public ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorTypeConverter))]
public enum ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType
{
    ApiKey,
}

sealed class ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorTypeConverter
    : JsonConverter<ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType>
{
    public override ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "api_key" => ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            _ => (ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ExpirationChangeLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey => "api_key",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(ExpirationChangeLedgerEntryEntryStatusConverter))]
public enum ExpirationChangeLedgerEntryEntryStatus
{
    Committed,
    Pending,
}

sealed class ExpirationChangeLedgerEntryEntryStatusConverter
    : JsonConverter<ExpirationChangeLedgerEntryEntryStatus>
{
    public override ExpirationChangeLedgerEntryEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "committed" => ExpirationChangeLedgerEntryEntryStatus.Committed,
            "pending" => ExpirationChangeLedgerEntryEntryStatus.Pending,
            _ => (ExpirationChangeLedgerEntryEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ExpirationChangeLedgerEntryEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ExpirationChangeLedgerEntryEntryStatus.Committed => "committed",
                ExpirationChangeLedgerEntryEntryStatus.Pending => "pending",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(ExpirationChangeLedgerEntryEntryTypeConverter))]
public enum ExpirationChangeLedgerEntryEntryType
{
    ExpirationChange,
}

sealed class ExpirationChangeLedgerEntryEntryTypeConverter
    : JsonConverter<ExpirationChangeLedgerEntryEntryType>
{
    public override ExpirationChangeLedgerEntryEntryType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "expiration_change" => ExpirationChangeLedgerEntryEntryType.ExpirationChange,
            _ => (ExpirationChangeLedgerEntryEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ExpirationChangeLedgerEntryEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ExpirationChangeLedgerEntryEntryType.ExpirationChange => "expiration_change",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
