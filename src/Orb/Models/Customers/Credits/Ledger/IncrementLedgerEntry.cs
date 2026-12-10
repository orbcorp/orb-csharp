using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.Credits.Ledger;

[JsonConverter(typeof(JsonModelConverter<IncrementLedgerEntry, IncrementLedgerEntryFromRaw>))]
public sealed record class IncrementLedgerEntry : JsonModel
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
    public required IncrementLedgerEntryActor? Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<IncrementLedgerEntryActor>("actor");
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

    public required ApiEnum<string, IncrementLedgerEntryEntryStatus> EntryStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, IncrementLedgerEntryEntryStatus>>(
                "entry_status"
            );
        }
        init { this._rawData.Set("entry_status", value); }
    }

    public required ApiEnum<string, IncrementLedgerEntryEntryType> EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, IncrementLedgerEntryEntryType>>(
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
    /// If the increment resulted in invoice creation, the list of created invoices
    /// </summary>
    public IReadOnlyList<Invoice>? CreatedInvoices
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Invoice>>("created_invoices");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Invoice>?>(
                "created_invoices",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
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
        foreach (var item in this.CreatedInvoices ?? [])
        {
            item.Validate();
        }
    }

    public IncrementLedgerEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IncrementLedgerEntry(IncrementLedgerEntry incrementLedgerEntry)
        : base(incrementLedgerEntry) { }
#pragma warning restore CS8618

    public IncrementLedgerEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IncrementLedgerEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IncrementLedgerEntryFromRaw.FromRawUnchecked"/>
    public static IncrementLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IncrementLedgerEntryFromRaw : IFromRawJson<IncrementLedgerEntry>
{
    /// <inheritdoc/>
    public IncrementLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => IncrementLedgerEntry.FromRawUnchecked(rawData);
}

/// <summary>
/// The dashboard user or API key that performed the ledger operation, discriminated
/// by `type`. Null when Orb performed it, such as a scheduled credit allocation,
/// usage deduction, expiration, top-up, or commitment true-up.
/// </summary>
[JsonConverter(typeof(IncrementLedgerEntryActorConverter))]
public record class IncrementLedgerEntryActor : ModelBase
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

    public IncrementLedgerEntryActor(
        IncrementLedgerEntryActorLedgerEntryUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public IncrementLedgerEntryActor(
        IncrementLedgerEntryActorLedgerEntryApiKeyActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public IncrementLedgerEntryActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="IncrementLedgerEntryActorLedgerEntryUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryUser(out var value)) {
    ///     // `value` is of type `IncrementLedgerEntryActorLedgerEntryUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryUser(
        [NotNullWhen(true)] out IncrementLedgerEntryActorLedgerEntryUserActor? value
    )
    {
        value = this.Value as IncrementLedgerEntryActorLedgerEntryUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="IncrementLedgerEntryActorLedgerEntryApiKeyActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryApiKey(out var value)) {
    ///     // `value` is of type `IncrementLedgerEntryActorLedgerEntryApiKeyActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryApiKey(
        [NotNullWhen(true)] out IncrementLedgerEntryActorLedgerEntryApiKeyActor? value
    )
    {
        value = this.Value as IncrementLedgerEntryActorLedgerEntryApiKeyActor;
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
    ///     (IncrementLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (IncrementLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<IncrementLedgerEntryActorLedgerEntryUserActor> ledgerEntryUser,
        System::Action<IncrementLedgerEntryActorLedgerEntryApiKeyActor> ledgerEntryApiKey
    )
    {
        switch (this.Value)
        {
            case IncrementLedgerEntryActorLedgerEntryUserActor value:
                ledgerEntryUser(value);
                break;
            case IncrementLedgerEntryActorLedgerEntryApiKeyActor value:
                ledgerEntryApiKey(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of IncrementLedgerEntryActor"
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
    ///     (IncrementLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (IncrementLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<IncrementLedgerEntryActorLedgerEntryUserActor, T> ledgerEntryUser,
        System::Func<IncrementLedgerEntryActorLedgerEntryApiKeyActor, T> ledgerEntryApiKey
    )
    {
        return this.Value switch
        {
            IncrementLedgerEntryActorLedgerEntryUserActor value => ledgerEntryUser(value),
            IncrementLedgerEntryActorLedgerEntryApiKeyActor value => ledgerEntryApiKey(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of IncrementLedgerEntryActor"
            ),
        };
    }

    public static implicit operator IncrementLedgerEntryActor(
        IncrementLedgerEntryActorLedgerEntryUserActor value
    ) => new(value);

    public static implicit operator IncrementLedgerEntryActor(
        IncrementLedgerEntryActorLedgerEntryApiKeyActor value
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
                "Data did not match any variant of IncrementLedgerEntryActor"
            );
        }
        this.Switch(
            (ledgerEntryUser) => ledgerEntryUser.Validate(),
            (ledgerEntryApiKey) => ledgerEntryApiKey.Validate()
        );
    }

    public virtual bool Equals(IncrementLedgerEntryActor? other) =>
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
            IncrementLedgerEntryActorLedgerEntryUserActor _ => 0,
            IncrementLedgerEntryActorLedgerEntryApiKeyActor _ => 1,
            _ => -1,
        };
    }
}

sealed class IncrementLedgerEntryActorConverter : JsonConverter<IncrementLedgerEntryActor?>
{
    public override IncrementLedgerEntryActor? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<IncrementLedgerEntryActorLedgerEntryUserActor>(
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
                JsonSerializer.Deserialize<IncrementLedgerEntryActorLedgerEntryApiKeyActor>(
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
        IncrementLedgerEntryActor? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        IncrementLedgerEntryActorLedgerEntryUserActor,
        IncrementLedgerEntryActorLedgerEntryUserActorFromRaw
    >)
)]
public sealed record class IncrementLedgerEntryActorLedgerEntryUserActor : JsonModel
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

    public required ApiEnum<string, IncrementLedgerEntryActorLedgerEntryUserActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, IncrementLedgerEntryActorLedgerEntryUserActorType>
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

    public IncrementLedgerEntryActorLedgerEntryUserActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IncrementLedgerEntryActorLedgerEntryUserActor(
        IncrementLedgerEntryActorLedgerEntryUserActor incrementLedgerEntryActorLedgerEntryUserActor
    )
        : base(incrementLedgerEntryActorLedgerEntryUserActor) { }
#pragma warning restore CS8618

    public IncrementLedgerEntryActorLedgerEntryUserActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IncrementLedgerEntryActorLedgerEntryUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IncrementLedgerEntryActorLedgerEntryUserActorFromRaw.FromRawUnchecked"/>
    public static IncrementLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IncrementLedgerEntryActorLedgerEntryUserActorFromRaw
    : IFromRawJson<IncrementLedgerEntryActorLedgerEntryUserActor>
{
    /// <inheritdoc/>
    public IncrementLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => IncrementLedgerEntryActorLedgerEntryUserActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(IncrementLedgerEntryActorLedgerEntryUserActorTypeConverter))]
public enum IncrementLedgerEntryActorLedgerEntryUserActorType
{
    User,
}

sealed class IncrementLedgerEntryActorLedgerEntryUserActorTypeConverter
    : JsonConverter<IncrementLedgerEntryActorLedgerEntryUserActorType>
{
    public override IncrementLedgerEntryActorLedgerEntryUserActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user" => IncrementLedgerEntryActorLedgerEntryUserActorType.User,
            _ => (IncrementLedgerEntryActorLedgerEntryUserActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IncrementLedgerEntryActorLedgerEntryUserActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IncrementLedgerEntryActorLedgerEntryUserActorType.User => "user",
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
        IncrementLedgerEntryActorLedgerEntryApiKeyActor,
        IncrementLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    >)
)]
public sealed record class IncrementLedgerEntryActorLedgerEntryApiKeyActor : JsonModel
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

    public required ApiEnum<string, IncrementLedgerEntryActorLedgerEntryApiKeyActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, IncrementLedgerEntryActorLedgerEntryApiKeyActorType>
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

    public IncrementLedgerEntryActorLedgerEntryApiKeyActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IncrementLedgerEntryActorLedgerEntryApiKeyActor(
        IncrementLedgerEntryActorLedgerEntryApiKeyActor incrementLedgerEntryActorLedgerEntryApiKeyActor
    )
        : base(incrementLedgerEntryActorLedgerEntryApiKeyActor) { }
#pragma warning restore CS8618

    public IncrementLedgerEntryActorLedgerEntryApiKeyActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IncrementLedgerEntryActorLedgerEntryApiKeyActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IncrementLedgerEntryActorLedgerEntryApiKeyActorFromRaw.FromRawUnchecked"/>
    public static IncrementLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IncrementLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    : IFromRawJson<IncrementLedgerEntryActorLedgerEntryApiKeyActor>
{
    /// <inheritdoc/>
    public IncrementLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => IncrementLedgerEntryActorLedgerEntryApiKeyActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(IncrementLedgerEntryActorLedgerEntryApiKeyActorTypeConverter))]
public enum IncrementLedgerEntryActorLedgerEntryApiKeyActorType
{
    ApiKey,
}

sealed class IncrementLedgerEntryActorLedgerEntryApiKeyActorTypeConverter
    : JsonConverter<IncrementLedgerEntryActorLedgerEntryApiKeyActorType>
{
    public override IncrementLedgerEntryActorLedgerEntryApiKeyActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "api_key" => IncrementLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            _ => (IncrementLedgerEntryActorLedgerEntryApiKeyActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IncrementLedgerEntryActorLedgerEntryApiKeyActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IncrementLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey => "api_key",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(IncrementLedgerEntryEntryStatusConverter))]
public enum IncrementLedgerEntryEntryStatus
{
    Committed,
    Pending,
}

sealed class IncrementLedgerEntryEntryStatusConverter
    : JsonConverter<IncrementLedgerEntryEntryStatus>
{
    public override IncrementLedgerEntryEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "committed" => IncrementLedgerEntryEntryStatus.Committed,
            "pending" => IncrementLedgerEntryEntryStatus.Pending,
            _ => (IncrementLedgerEntryEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IncrementLedgerEntryEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IncrementLedgerEntryEntryStatus.Committed => "committed",
                IncrementLedgerEntryEntryStatus.Pending => "pending",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(IncrementLedgerEntryEntryTypeConverter))]
public enum IncrementLedgerEntryEntryType
{
    Increment,
}

sealed class IncrementLedgerEntryEntryTypeConverter : JsonConverter<IncrementLedgerEntryEntryType>
{
    public override IncrementLedgerEntryEntryType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "increment" => IncrementLedgerEntryEntryType.Increment,
            _ => (IncrementLedgerEntryEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        IncrementLedgerEntryEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                IncrementLedgerEntryEntryType.Increment => "increment",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
