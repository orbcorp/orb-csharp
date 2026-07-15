using System;
using Orb.Models.Invoices;

namespace Orb.Tests.Models.Invoices;

public class InvoiceRegenerateInvoicePdfParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InvoiceRegenerateInvoicePdfParams { InvoiceID = "invoice_id" };

        string expectedInvoiceID = "invoice_id";

        Assert.Equal(expectedInvoiceID, parameters.InvoiceID);
    }

    [Fact]
    public void Url_Works()
    {
        InvoiceRegenerateInvoicePdfParams parameters = new() { InvoiceID = "invoice_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/invoices/invoice_id/regenerate_invoice_pdf"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InvoiceRegenerateInvoicePdfParams { InvoiceID = "invoice_id" };

        InvoiceRegenerateInvoicePdfParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
