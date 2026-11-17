using System.Text.Json;
using System.Text.Json.Serialization;
using Orb.Exceptions;
using System = System;

namespace Orb.Models.Invoices;

[JsonConverter(typeof(InvoiceStatusFilterConverter))]
public enum InvoiceStatusFilter
{
    Draft,
    Issued,
    Paid,
    Synced,
    Void,
}

sealed class InvoiceStatusFilterConverter : JsonConverter<InvoiceStatusFilter>
{
    public override InvoiceStatusFilter Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "draft" => InvoiceStatusFilter.Draft,
            "issued" => InvoiceStatusFilter.Issued,
            "paid" => InvoiceStatusFilter.Paid,
            "synced" => InvoiceStatusFilter.Synced,
            "void" => InvoiceStatusFilter.Void,
            _ => (InvoiceStatusFilter)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        InvoiceStatusFilter value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                InvoiceStatusFilter.Draft => "draft",
                InvoiceStatusFilter.Issued => "issued",
                InvoiceStatusFilter.Paid => "paid",
                InvoiceStatusFilter.Synced => "synced",
                InvoiceStatusFilter.Void => "void",
                _ => throw new OrbInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
