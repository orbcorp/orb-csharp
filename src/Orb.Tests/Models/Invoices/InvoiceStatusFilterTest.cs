using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Invoices;

namespace Orb.Tests.Models.Invoices;

public class InvoiceStatusFilterTest : TestBase
{
    [Theory]
    [InlineData(InvoiceStatusFilter.Draft)]
    [InlineData(InvoiceStatusFilter.Issued)]
    [InlineData(InvoiceStatusFilter.Paid)]
    [InlineData(InvoiceStatusFilter.Synced)]
    [InlineData(InvoiceStatusFilter.Void)]
    public void Validation_Works(InvoiceStatusFilter rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceStatusFilter> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, InvoiceStatusFilter>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(InvoiceStatusFilter.Draft)]
    [InlineData(InvoiceStatusFilter.Issued)]
    [InlineData(InvoiceStatusFilter.Paid)]
    [InlineData(InvoiceStatusFilter.Synced)]
    [InlineData(InvoiceStatusFilter.Void)]
    public void SerializationRoundtrip_Works(InvoiceStatusFilter rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, InvoiceStatusFilter> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, InvoiceStatusFilter>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, InvoiceStatusFilter>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, InvoiceStatusFilter>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
