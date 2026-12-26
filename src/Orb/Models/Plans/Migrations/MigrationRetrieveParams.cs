using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Plans.Migrations;

/// <summary>
/// This endpoint returns a migration for a plan, identified by its ID. A migration
/// moves a plan's subscriptions onto a new version of that plan; the response reports
/// the effective time it is scheduled for and its current status.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class MigrationRetrieveParams : ParamsBase
{
    public required string PlanID { get; init; }

    public string? MigrationID { get; init; }

    public MigrationRetrieveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MigrationRetrieveParams(MigrationRetrieveParams migrationRetrieveParams)
        : base(migrationRetrieveParams)
    {
        this.PlanID = migrationRetrieveParams.PlanID;
        this.MigrationID = migrationRetrieveParams.MigrationID;
    }
#pragma warning restore CS8618

    public MigrationRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MigrationRetrieveParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string planID,
        string migrationID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.PlanID = planID;
        this.MigrationID = migrationID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static MigrationRetrieveParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string planID,
        string migrationID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            planID,
            migrationID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["PlanID"] = JsonSerializer.SerializeToElement(this.PlanID),
                    ["MigrationID"] = JsonSerializer.SerializeToElement(this.MigrationID),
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

    public virtual bool Equals(MigrationRetrieveParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.PlanID.Equals(other.PlanID)
            && (this.MigrationID?.Equals(other.MigrationID) ?? other.MigrationID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/plans/{0}/migrations/{1}",
                    ParamsBase.EscapePathParam(this.PlanID),
                    ParamsBase.EscapePathParam(this.MigrationID)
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
