using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Customers.Credits.Ledger;

[JsonConverter(typeof(JsonModelConverter<VoidLedgerEntry, VoidLedgerEntryFromRaw>))]
public sealed record class VoidLedgerEntry : JsonModel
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
    public required VoidLedgerEntryActor? Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoidLedgerEntryActor>("actor");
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

    public required ApiEnum<string, VoidLedgerEntryEntryStatus> EntryStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, VoidLedgerEntryEntryStatus>>(
                "entry_status"
            );
        }
        init { this._rawData.Set("entry_status", value); }
    }

    public required ApiEnum<string, VoidLedgerEntryEntryType> EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, VoidLedgerEntryEntryType>>(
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

    public required double VoidAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("void_amount");
        }
        init { this._rawData.Set("void_amount", value); }
    }

    public required string? VoidReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("void_reason");
        }
        init { this._rawData.Set("void_reason", value); }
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
        _ = this.VoidAmount;
        _ = this.VoidReason;
    }

    public VoidLedgerEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoidLedgerEntry(VoidLedgerEntry voidLedgerEntry)
        : base(voidLedgerEntry) { }
#pragma warning restore CS8618

    public VoidLedgerEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VoidLedgerEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VoidLedgerEntryFromRaw.FromRawUnchecked"/>
    public static VoidLedgerEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VoidLedgerEntryFromRaw : IFromRawJson<VoidLedgerEntry>
{
    /// <inheritdoc/>
    public VoidLedgerEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        VoidLedgerEntry.FromRawUnchecked(rawData);
}

/// <summary>
/// The dashboard user or API key that performed the ledger operation, discriminated
/// by `type`. Null when Orb performed it, such as a scheduled credit allocation,
/// usage deduction, expiration, top-up, or commitment true-up.
/// </summary>
[JsonConverter(typeof(VoidLedgerEntryActorConverter))]
public record class VoidLedgerEntryActor : ModelBase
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

    public VoidLedgerEntryActor(
        VoidLedgerEntryActorLedgerEntryUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoidLedgerEntryActor(
        VoidLedgerEntryActorLedgerEntryApiKeyActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoidLedgerEntryActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="VoidLedgerEntryActorLedgerEntryUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryUser(out var value)) {
    ///     // `value` is of type `VoidLedgerEntryActorLedgerEntryUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryUser(
        [NotNullWhen(true)] out VoidLedgerEntryActorLedgerEntryUserActor? value
    )
    {
        value = this.Value as VoidLedgerEntryActorLedgerEntryUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="VoidLedgerEntryActorLedgerEntryApiKeyActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryApiKey(out var value)) {
    ///     // `value` is of type `VoidLedgerEntryActorLedgerEntryApiKeyActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryApiKey(
        [NotNullWhen(true)] out VoidLedgerEntryActorLedgerEntryApiKeyActor? value
    )
    {
        value = this.Value as VoidLedgerEntryActorLedgerEntryApiKeyActor;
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
    ///     (VoidLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (VoidLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<VoidLedgerEntryActorLedgerEntryUserActor> ledgerEntryUser,
        System::Action<VoidLedgerEntryActorLedgerEntryApiKeyActor> ledgerEntryApiKey
    )
    {
        switch (this.Value)
        {
            case VoidLedgerEntryActorLedgerEntryUserActor value:
                ledgerEntryUser(value);
                break;
            case VoidLedgerEntryActorLedgerEntryApiKeyActor value:
                ledgerEntryApiKey(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of VoidLedgerEntryActor"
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
    ///     (VoidLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (VoidLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<VoidLedgerEntryActorLedgerEntryUserActor, T> ledgerEntryUser,
        System::Func<VoidLedgerEntryActorLedgerEntryApiKeyActor, T> ledgerEntryApiKey
    )
    {
        return this.Value switch
        {
            VoidLedgerEntryActorLedgerEntryUserActor value => ledgerEntryUser(value),
            VoidLedgerEntryActorLedgerEntryApiKeyActor value => ledgerEntryApiKey(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of VoidLedgerEntryActor"
            ),
        };
    }

    public static implicit operator VoidLedgerEntryActor(
        VoidLedgerEntryActorLedgerEntryUserActor value
    ) => new(value);

    public static implicit operator VoidLedgerEntryActor(
        VoidLedgerEntryActorLedgerEntryApiKeyActor value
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
                "Data did not match any variant of VoidLedgerEntryActor"
            );
        }
        this.Switch(
            (ledgerEntryUser) => ledgerEntryUser.Validate(),
            (ledgerEntryApiKey) => ledgerEntryApiKey.Validate()
        );
    }

    public virtual bool Equals(VoidLedgerEntryActor? other) =>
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
            VoidLedgerEntryActorLedgerEntryUserActor _ => 0,
            VoidLedgerEntryActorLedgerEntryApiKeyActor _ => 1,
            _ => -1,
        };
    }
}

sealed class VoidLedgerEntryActorConverter : JsonConverter<VoidLedgerEntryActor?>
{
    public override VoidLedgerEntryActor? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<VoidLedgerEntryActorLedgerEntryUserActor>(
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
                JsonSerializer.Deserialize<VoidLedgerEntryActorLedgerEntryApiKeyActor>(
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
        VoidLedgerEntryActor? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        VoidLedgerEntryActorLedgerEntryUserActor,
        VoidLedgerEntryActorLedgerEntryUserActorFromRaw
    >)
)]
public sealed record class VoidLedgerEntryActorLedgerEntryUserActor : JsonModel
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

    public required ApiEnum<string, VoidLedgerEntryActorLedgerEntryUserActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VoidLedgerEntryActorLedgerEntryUserActorType>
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

    public VoidLedgerEntryActorLedgerEntryUserActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoidLedgerEntryActorLedgerEntryUserActor(
        VoidLedgerEntryActorLedgerEntryUserActor voidLedgerEntryActorLedgerEntryUserActor
    )
        : base(voidLedgerEntryActorLedgerEntryUserActor) { }
#pragma warning restore CS8618

    public VoidLedgerEntryActorLedgerEntryUserActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VoidLedgerEntryActorLedgerEntryUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VoidLedgerEntryActorLedgerEntryUserActorFromRaw.FromRawUnchecked"/>
    public static VoidLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VoidLedgerEntryActorLedgerEntryUserActorFromRaw
    : IFromRawJson<VoidLedgerEntryActorLedgerEntryUserActor>
{
    /// <inheritdoc/>
    public VoidLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VoidLedgerEntryActorLedgerEntryUserActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(VoidLedgerEntryActorLedgerEntryUserActorTypeConverter))]
public enum VoidLedgerEntryActorLedgerEntryUserActorType
{
    User,
}

sealed class VoidLedgerEntryActorLedgerEntryUserActorTypeConverter
    : JsonConverter<VoidLedgerEntryActorLedgerEntryUserActorType>
{
    public override VoidLedgerEntryActorLedgerEntryUserActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user" => VoidLedgerEntryActorLedgerEntryUserActorType.User,
            _ => (VoidLedgerEntryActorLedgerEntryUserActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidLedgerEntryActorLedgerEntryUserActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidLedgerEntryActorLedgerEntryUserActorType.User => "user",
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
        VoidLedgerEntryActorLedgerEntryApiKeyActor,
        VoidLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    >)
)]
public sealed record class VoidLedgerEntryActorLedgerEntryApiKeyActor : JsonModel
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

    public required ApiEnum<string, VoidLedgerEntryActorLedgerEntryApiKeyActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VoidLedgerEntryActorLedgerEntryApiKeyActorType>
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

    public VoidLedgerEntryActorLedgerEntryApiKeyActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoidLedgerEntryActorLedgerEntryApiKeyActor(
        VoidLedgerEntryActorLedgerEntryApiKeyActor voidLedgerEntryActorLedgerEntryApiKeyActor
    )
        : base(voidLedgerEntryActorLedgerEntryApiKeyActor) { }
#pragma warning restore CS8618

    public VoidLedgerEntryActorLedgerEntryApiKeyActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VoidLedgerEntryActorLedgerEntryApiKeyActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VoidLedgerEntryActorLedgerEntryApiKeyActorFromRaw.FromRawUnchecked"/>
    public static VoidLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VoidLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    : IFromRawJson<VoidLedgerEntryActorLedgerEntryApiKeyActor>
{
    /// <inheritdoc/>
    public VoidLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VoidLedgerEntryActorLedgerEntryApiKeyActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(VoidLedgerEntryActorLedgerEntryApiKeyActorTypeConverter))]
public enum VoidLedgerEntryActorLedgerEntryApiKeyActorType
{
    ApiKey,
}

sealed class VoidLedgerEntryActorLedgerEntryApiKeyActorTypeConverter
    : JsonConverter<VoidLedgerEntryActorLedgerEntryApiKeyActorType>
{
    public override VoidLedgerEntryActorLedgerEntryApiKeyActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "api_key" => VoidLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            _ => (VoidLedgerEntryActorLedgerEntryApiKeyActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidLedgerEntryActorLedgerEntryApiKeyActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey => "api_key",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(VoidLedgerEntryEntryStatusConverter))]
public enum VoidLedgerEntryEntryStatus
{
    Committed,
    Pending,
}

sealed class VoidLedgerEntryEntryStatusConverter : JsonConverter<VoidLedgerEntryEntryStatus>
{
    public override VoidLedgerEntryEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "committed" => VoidLedgerEntryEntryStatus.Committed,
            "pending" => VoidLedgerEntryEntryStatus.Pending,
            _ => (VoidLedgerEntryEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidLedgerEntryEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidLedgerEntryEntryStatus.Committed => "committed",
                VoidLedgerEntryEntryStatus.Pending => "pending",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(VoidLedgerEntryEntryTypeConverter))]
public enum VoidLedgerEntryEntryType
{
    Void,
}

sealed class VoidLedgerEntryEntryTypeConverter : JsonConverter<VoidLedgerEntryEntryType>
{
    public override VoidLedgerEntryEntryType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "void" => VoidLedgerEntryEntryType.Void,
            _ => (VoidLedgerEntryEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidLedgerEntryEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidLedgerEntryEntryType.Void => "void",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
