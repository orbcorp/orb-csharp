using System;
using Orb.Models.Invoices;

namespace Orb.Tests.Models.Invoices;

public class InvoiceFetchParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InvoiceFetchParams
        {
            InvoiceID = "invoice_id",
            IncludeZeroQuantityLineItems = true,
        };

        string expectedInvoiceID = "invoice_id";
        bool expectedIncludeZeroQuantityLineItems = true;

        Assert.Equal(expectedInvoiceID, parameters.InvoiceID);
        Assert.Equal(expectedIncludeZeroQuantityLineItems, parameters.IncludeZeroQuantityLineItems);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InvoiceFetchParams { InvoiceID = "invoice_id" };

        Assert.Null(parameters.IncludeZeroQuantityLineItems);
        Assert.False(parameters.RawQueryData.ContainsKey("include_zero_quantity_line_items"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new InvoiceFetchParams
        {
            InvoiceID = "invoice_id",

            IncludeZeroQuantityLineItems = null,
        };

        Assert.Null(parameters.IncludeZeroQuantityLineItems);
        Assert.True(parameters.RawQueryData.ContainsKey("include_zero_quantity_line_items"));
    }

    [Fact]
    public void Url_Works()
    {
        InvoiceFetchParams parameters = new()
        {
            InvoiceID = "invoice_id",
            IncludeZeroQuantityLineItems = true,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/invoices/invoice_id?include_zero_quantity_line_items=true"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InvoiceFetchParams
        {
            InvoiceID = "invoice_id",
            IncludeZeroQuantityLineItems = true,
        };

        InvoiceFetchParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
