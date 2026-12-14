using System;
using Orb.Models.Invoices;

namespace Orb.Tests.Models.Invoices;

public class InvoiceResetHostedInvoiceUrlParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InvoiceResetHostedInvoiceUrlParams { InvoiceID = "invoice_id" };

        string expectedInvoiceID = "invoice_id";

        Assert.Equal(expectedInvoiceID, parameters.InvoiceID);
    }

    [Fact]
    public void Url_Works()
    {
        InvoiceResetHostedInvoiceUrlParams parameters = new() { InvoiceID = "invoice_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://api.withorb.com/v1/invoices/invoice_id/reset_hosted_invoice_url"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InvoiceResetHostedInvoiceUrlParams { InvoiceID = "invoice_id" };

        InvoiceResetHostedInvoiceUrlParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
