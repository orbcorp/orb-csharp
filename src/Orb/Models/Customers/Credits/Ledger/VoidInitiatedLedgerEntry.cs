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
    typeof(JsonModelConverter<VoidInitiatedLedgerEntry, VoidInitiatedLedgerEntryFromRaw>)
)]
public sealed record class VoidInitiatedLedgerEntry : JsonModel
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
    public required VoidInitiatedLedgerEntryActor? Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<VoidInitiatedLedgerEntryActor>("actor");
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

    public required ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus> EntryStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VoidInitiatedLedgerEntryEntryStatus>
            >("entry_status");
        }
        init { this._rawData.Set("entry_status", value); }
    }

    public required ApiEnum<string, VoidInitiatedLedgerEntryEntryType> EntryType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VoidInitiatedLedgerEntryEntryType>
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

    public required System::DateTimeOffset NewBlockExpiryDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("new_block_expiry_date");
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
        _ = this.NewBlockExpiryDate;
        _ = this.StartingBalance;
        _ = this.VoidAmount;
        _ = this.VoidReason;
    }

    public VoidInitiatedLedgerEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoidInitiatedLedgerEntry(VoidInitiatedLedgerEntry voidInitiatedLedgerEntry)
        : base(voidInitiatedLedgerEntry) { }
#pragma warning restore CS8618

    public VoidInitiatedLedgerEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VoidInitiatedLedgerEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VoidInitiatedLedgerEntryFromRaw.FromRawUnchecked"/>
    public static VoidInitiatedLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VoidInitiatedLedgerEntryFromRaw : IFromRawJson<VoidInitiatedLedgerEntry>
{
    /// <inheritdoc/>
    public VoidInitiatedLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VoidInitiatedLedgerEntry.FromRawUnchecked(rawData);
}

/// <summary>
/// The dashboard user or API key that performed the ledger operation, discriminated
/// by `type`. Null when Orb performed it, such as a scheduled credit allocation,
/// usage deduction, expiration, top-up, or commitment true-up.
/// </summary>
[JsonConverter(typeof(VoidInitiatedLedgerEntryActorConverter))]
public record class VoidInitiatedLedgerEntryActor : ModelBase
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

    public VoidInitiatedLedgerEntryActor(
        VoidInitiatedLedgerEntryActorLedgerEntryUserActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoidInitiatedLedgerEntryActor(
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public VoidInitiatedLedgerEntryActor(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="VoidInitiatedLedgerEntryActorLedgerEntryUserActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryUser(out var value)) {
    ///     // `value` is of type `VoidInitiatedLedgerEntryActorLedgerEntryUserActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryUser(
        [NotNullWhen(true)] out VoidInitiatedLedgerEntryActorLedgerEntryUserActor? value
    )
    {
        value = this.Value as VoidInitiatedLedgerEntryActorLedgerEntryUserActor;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLedgerEntryApiKey(out var value)) {
    ///     // `value` is of type `VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLedgerEntryApiKey(
        [NotNullWhen(true)] out VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor? value
    )
    {
        value = this.Value as VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor;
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
    ///     (VoidInitiatedLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<VoidInitiatedLedgerEntryActorLedgerEntryUserActor> ledgerEntryUser,
        System::Action<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor> ledgerEntryApiKey
    )
    {
        switch (this.Value)
        {
            case VoidInitiatedLedgerEntryActorLedgerEntryUserActor value:
                ledgerEntryUser(value);
                break;
            case VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor value:
                ledgerEntryApiKey(value);
                break;
            default:
                throw new OrbInvalidDataException(
                    "Data did not match any variant of VoidInitiatedLedgerEntryActor"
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
    ///     (VoidInitiatedLedgerEntryActorLedgerEntryUserActor value) =&gt; {...},
    ///     (VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<VoidInitiatedLedgerEntryActorLedgerEntryUserActor, T> ledgerEntryUser,
        System::Func<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor, T> ledgerEntryApiKey
    )
    {
        return this.Value switch
        {
            VoidInitiatedLedgerEntryActorLedgerEntryUserActor value => ledgerEntryUser(value),
            VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor value => ledgerEntryApiKey(value),
            _ => throw new OrbInvalidDataException(
                "Data did not match any variant of VoidInitiatedLedgerEntryActor"
            ),
        };
    }

    public static implicit operator VoidInitiatedLedgerEntryActor(
        VoidInitiatedLedgerEntryActorLedgerEntryUserActor value
    ) => new(value);

    public static implicit operator VoidInitiatedLedgerEntryActor(
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor value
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
                "Data did not match any variant of VoidInitiatedLedgerEntryActor"
            );
        }
        this.Switch(
            (ledgerEntryUser) => ledgerEntryUser.Validate(),
            (ledgerEntryApiKey) => ledgerEntryApiKey.Validate()
        );
    }

    public virtual bool Equals(VoidInitiatedLedgerEntryActor? other) =>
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
            VoidInitiatedLedgerEntryActorLedgerEntryUserActor _ => 0,
            VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor _ => 1,
            _ => -1,
        };
    }
}

sealed class VoidInitiatedLedgerEntryActorConverter : JsonConverter<VoidInitiatedLedgerEntryActor?>
{
    public override VoidInitiatedLedgerEntryActor? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActorLedgerEntryUserActor>(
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
                JsonSerializer.Deserialize<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor>(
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
        VoidInitiatedLedgerEntryActor? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        VoidInitiatedLedgerEntryActorLedgerEntryUserActor,
        VoidInitiatedLedgerEntryActorLedgerEntryUserActorFromRaw
    >)
)]
public sealed record class VoidInitiatedLedgerEntryActorLedgerEntryUserActor : JsonModel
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

    public required ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryUserActorType>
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

    public VoidInitiatedLedgerEntryActorLedgerEntryUserActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoidInitiatedLedgerEntryActorLedgerEntryUserActor(
        VoidInitiatedLedgerEntryActorLedgerEntryUserActor voidInitiatedLedgerEntryActorLedgerEntryUserActor
    )
        : base(voidInitiatedLedgerEntryActorLedgerEntryUserActor) { }
#pragma warning restore CS8618

    public VoidInitiatedLedgerEntryActorLedgerEntryUserActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VoidInitiatedLedgerEntryActorLedgerEntryUserActor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VoidInitiatedLedgerEntryActorLedgerEntryUserActorFromRaw.FromRawUnchecked"/>
    public static VoidInitiatedLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VoidInitiatedLedgerEntryActorLedgerEntryUserActorFromRaw
    : IFromRawJson<VoidInitiatedLedgerEntryActorLedgerEntryUserActor>
{
    /// <inheritdoc/>
    public VoidInitiatedLedgerEntryActorLedgerEntryUserActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VoidInitiatedLedgerEntryActorLedgerEntryUserActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(VoidInitiatedLedgerEntryActorLedgerEntryUserActorTypeConverter))]
public enum VoidInitiatedLedgerEntryActorLedgerEntryUserActorType
{
    User,
}

sealed class VoidInitiatedLedgerEntryActorLedgerEntryUserActorTypeConverter
    : JsonConverter<VoidInitiatedLedgerEntryActorLedgerEntryUserActorType>
{
    public override VoidInitiatedLedgerEntryActorLedgerEntryUserActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user" => VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User,
            _ => (VoidInitiatedLedgerEntryActorLedgerEntryUserActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidInitiatedLedgerEntryActorLedgerEntryUserActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidInitiatedLedgerEntryActorLedgerEntryUserActorType.User => "user",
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
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor,
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    >)
)]
public sealed record class VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor : JsonModel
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

    public required ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType>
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

    public VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor(
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor voidInitiatedLedgerEntryActorLedgerEntryApiKeyActor
    )
        : base(voidInitiatedLedgerEntryActorLedgerEntryApiKeyActor) { }
#pragma warning restore CS8618

    public VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorFromRaw.FromRawUnchecked"/>
    public static VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorFromRaw
    : IFromRawJson<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor>
{
    /// <inheritdoc/>
    public VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActor.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorTypeConverter))]
public enum VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType
{
    ApiKey,
}

sealed class VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorTypeConverter
    : JsonConverter<VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType>
{
    public override VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "api_key" => VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey,
            _ => (VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidInitiatedLedgerEntryActorLedgerEntryApiKeyActorType.ApiKey => "api_key",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(VoidInitiatedLedgerEntryEntryStatusConverter))]
public enum VoidInitiatedLedgerEntryEntryStatus
{
    Committed,
    Pending,
}

sealed class VoidInitiatedLedgerEntryEntryStatusConverter
    : JsonConverter<VoidInitiatedLedgerEntryEntryStatus>
{
    public override VoidInitiatedLedgerEntryEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "committed" => VoidInitiatedLedgerEntryEntryStatus.Committed,
            "pending" => VoidInitiatedLedgerEntryEntryStatus.Pending,
            _ => (VoidInitiatedLedgerEntryEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidInitiatedLedgerEntryEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidInitiatedLedgerEntryEntryStatus.Committed => "committed",
                VoidInitiatedLedgerEntryEntryStatus.Pending => "pending",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(VoidInitiatedLedgerEntryEntryTypeConverter))]
public enum VoidInitiatedLedgerEntryEntryType
{
    VoidInitiated,
}

sealed class VoidInitiatedLedgerEntryEntryTypeConverter
    : JsonConverter<VoidInitiatedLedgerEntryEntryType>
{
    public override VoidInitiatedLedgerEntryEntryType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "void_initiated" => VoidInitiatedLedgerEntryEntryType.VoidInitiated,
            _ => (VoidInitiatedLedgerEntryEntryType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        VoidInitiatedLedgerEntryEntryType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                VoidInitiatedLedgerEntryEntryType.VoidInitiated => "void_initiated",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
