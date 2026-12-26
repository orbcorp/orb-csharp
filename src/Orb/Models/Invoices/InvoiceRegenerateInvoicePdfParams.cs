using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Orb.Core;

namespace Orb.Models.Invoices;

/// <summary>
/// This endpoint triggers a regeneration of the PDF for a finalized invoice.
///
/// <para>The invoice must be finalized (`issued`, `paid`, `synced`, or `void`) and
/// must already have an existing PDF. The original PDF is archived (not permanently
/// deleted) to maintain an audit trail.</para>
///
/// <para>**Important Legal Considerations:**</para>
///
/// <para>Regenerating invoice PDFs may not be permitted in all jurisdictions. Many
/// tax authorities require that issued invoices remain unmodified. Before using this
/// endpoint, ensure that:</para>
///
/// <para>- Your local tax regulations permit modification of issued billing documents
/// - You have a legitimate business reason (e.g., fixing template errors, updating
/// branding) - You maintain proper records of the original PDF (archived automatically
/// by Orb)</para>
///
/// <para>Recommended use cases: - Correcting template rendering issues - Applying
/// updated company branding - Updating customer data that was incorrect at issuance</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class InvoiceRegenerateInvoicePdfParams : ParamsBase
{
    public string? InvoiceID { get; init; }

    public InvoiceRegenerateInvoicePdfParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvoiceRegenerateInvoicePdfParams(
        InvoiceRegenerateInvoicePdfParams invoiceRegenerateInvoicePdfParams
    )
        : base(invoiceRegenerateInvoicePdfParams)
    {
        this.InvoiceID = invoiceRegenerateInvoicePdfParams.InvoiceID;
    }
#pragma warning restore CS8618

    public InvoiceRegenerateInvoicePdfParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvoiceRegenerateInvoicePdfParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string invoiceID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.InvoiceID = invoiceID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static InvoiceRegenerateInvoicePdfParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string invoiceID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            invoiceID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["InvoiceID"] = JsonSerializer.SerializeToElement(this.InvoiceID),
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

    public virtual bool Equals(InvoiceRegenerateInvoicePdfParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.InvoiceID?.Equals(other.InvoiceID) ?? other.InvoiceID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/invoices/{0}/regenerate_invoice_pdf",
                    ParamsBase.EscapePathParam(this.InvoiceID)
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
