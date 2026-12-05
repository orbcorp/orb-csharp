using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Core;

namespace Orb.Models.Licenses;

/// <summary>
/// This endpoint sets many licenses on a subscription active or inactive in one request,
/// 100 at most by default.
///
/// <para>Each operation names a license and the state it should end up in. A license
/// already in that state is left `unchanged`, so a request can be repeated safely.
/// The request is all or nothing: if any operation is invalid, nothing is written
/// and the error lists every invalid operation.</para>
///
/// <para>Setting a license's state replaces what was scheduled for it. Activating
/// cancels later licenses scheduled for the same external id, and deactivating cancels
/// the ones that would start on or after the deactivation date.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class LicenseBulkSetStateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// The licenses to set active or inactive, 100 at most by default. A license
    /// can appear only once.
    /// </summary>
    public required IReadOnlyList<Operation> Operations
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<Operation>>("operations");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<Operation>>(
                "operations",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string SubscriptionID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("subscription_id");
        }
        init { this._rawBodyData.Set("subscription_id", value); }
    }

    public LicenseBulkSetStateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LicenseBulkSetStateParams(LicenseBulkSetStateParams licenseBulkSetStateParams)
        : base(licenseBulkSetStateParams)
    {
        this._rawBodyData = new(licenseBulkSetStateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public LicenseBulkSetStateParams(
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
    LicenseBulkSetStateParams(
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
    public static LicenseBulkSetStateParams FromRawUnchecked(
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

    public virtual bool Equals(LicenseBulkSetStateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/licenses/bulk")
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

[JsonConverter(typeof(JsonModelConverter<Operation, OperationFromRaw>))]
public sealed record class Operation : JsonModel
{
    /// <summary>
    /// The state the license should end up in.
    /// </summary>
    public required bool Active
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("active");
        }
        init { this._rawData.Set("active", value); }
    }

    /// <summary>
    /// The external identifier for the license.
    /// </summary>
    public required string ExternalLicenseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("external_license_id");
        }
        init { this._rawData.Set("external_license_id", value); }
    }

    public required string LicenseTypeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("license_type_id");
        }
        init { this._rawData.Set("license_type_id", value); }
    }

    /// <summary>
    /// When the change takes effect, at the start of this date in the customer's
    /// timezone. Defaults to today for an activation and tomorrow for a deactivation.
    /// A deactivation date of today or earlier means tomorrow.
    /// </summary>
    public string? Date
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("date");
        }
        init { this._rawData.Set("date", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Active;
        _ = this.ExternalLicenseID;
        _ = this.LicenseTypeID;
        _ = this.Date;
    }

    public Operation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Operation(Operation operation)
        : base(operation) { }
#pragma warning restore CS8618

    public Operation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Operation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OperationFromRaw.FromRawUnchecked"/>
    public static Operation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OperationFromRaw : IFromRawJson<Operation>
{
    /// <inheritdoc/>
    public Operation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Operation.FromRawUnchecked(rawData);
}
