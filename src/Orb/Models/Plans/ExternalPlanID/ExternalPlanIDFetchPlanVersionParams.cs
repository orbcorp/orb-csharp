using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Plans.ExternalPlanID;

/// <summary>
/// This endpoint is used to fetch a plan version. It returns the phases, prices,
/// and adjustments present on this version of the plan.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class ExternalPlanIDFetchPlanVersionParams : ParamsBase
{
    public required string ExternalPlanID { get; init; }

    public string? Version { get; init; }

    public ExternalPlanIDFetchPlanVersionParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ExternalPlanIDFetchPlanVersionParams(
        ExternalPlanIDFetchPlanVersionParams externalPlanIDFetchPlanVersionParams
    )
        : base(externalPlanIDFetchPlanVersionParams)
    {
        this.ExternalPlanID = externalPlanIDFetchPlanVersionParams.ExternalPlanID;
        this.Version = externalPlanIDFetchPlanVersionParams.Version;
    }
#pragma warning restore CS8618

    public ExternalPlanIDFetchPlanVersionParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ExternalPlanIDFetchPlanVersionParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string externalPlanID,
        string version
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.ExternalPlanID = externalPlanID;
        this.Version = version;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ExternalPlanIDFetchPlanVersionParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string externalPlanID,
        string version
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            externalPlanID,
            version
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ExternalPlanID"] = JsonSerializer.SerializeToElement(this.ExternalPlanID),
                    ["Version"] = JsonSerializer.SerializeToElement(this.Version),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ExternalPlanIDFetchPlanVersionParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.ExternalPlanID.Equals(other.ExternalPlanID)
            && (this.Version?.Equals(other.Version) ?? other.Version == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/plans/external_plan_id/{0}/versions/{1}",
                    ParamsBase.EscapePathParam(this.ExternalPlanID),
                    ParamsBase.EscapePathParam(this.Version)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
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
