using System;
using Orb.Models.Invoices;

namespace Orb.Tests.Models.Invoices;

public class InvoicePayParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new InvoicePayParams
        {
            InvoiceID = "invoice_id",
            SharedPaymentTokenID = "shared_payment_token_id",
        };

        string expectedInvoiceID = "invoice_id";
        string expectedSharedPaymentTokenID = "shared_payment_token_id";

        Assert.Equal(expectedInvoiceID, parameters.InvoiceID);
        Assert.Equal(expectedSharedPaymentTokenID, parameters.SharedPaymentTokenID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new InvoicePayParams { InvoiceID = "invoice_id" };

        Assert.Null(parameters.SharedPaymentTokenID);
        Assert.False(parameters.RawBodyData.ContainsKey("shared_payment_token_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new InvoicePayParams
        {
            InvoiceID = "invoice_id",

            SharedPaymentTokenID = null,
        };

        Assert.Null(parameters.SharedPaymentTokenID);
        Assert.True(parameters.RawBodyData.ContainsKey("shared_payment_token_id"));
    }

    [Fact]
    public void Url_Works()
    {
        InvoicePayParams parameters = new() { InvoiceID = "invoice_id" };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/invoices/invoice_id/pay"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new InvoicePayParams
        {
            InvoiceID = "invoice_id",
            SharedPaymentTokenID = "shared_payment_token_id",
        };

        InvoicePayParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
