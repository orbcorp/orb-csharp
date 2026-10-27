using System;
using System.Text.Json;
using Orb.Core;
using Orb.Models.Customers.Credits;

namespace Orb.Tests.Models.Customers.Credits;

public class CreditFetchBalanceByExternalIDResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditFetchBalanceByExternalIDResponse
        {
            Balance = 0,
            Currency = "currency",
            NextExpiryBalance = 0,
            NextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PendingPaymentBalance = 0,
        };

        double expectedBalance = 0;
        string expectedCurrency = "currency";
        double expectedNextExpiryBalance = 0;
        DateTimeOffset expectedNextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        double expectedPendingPaymentBalance = 0;

        Assert.Equal(expectedBalance, model.Balance);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedNextExpiryBalance, model.NextExpiryBalance);
        Assert.Equal(expectedNextExpiryDate, model.NextExpiryDate);
        Assert.Equal(expectedPendingPaymentBalance, model.PendingPaymentBalance);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditFetchBalanceByExternalIDResponse
        {
            Balance = 0,
            Currency = "currency",
            NextExpiryBalance = 0,
            NextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PendingPaymentBalance = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditFetchBalanceByExternalIDResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditFetchBalanceByExternalIDResponse
        {
            Balance = 0,
            Currency = "currency",
            NextExpiryBalance = 0,
            NextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PendingPaymentBalance = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditFetchBalanceByExternalIDResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        double expectedBalance = 0;
        string expectedCurrency = "currency";
        double expectedNextExpiryBalance = 0;
        DateTimeOffset expectedNextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        double expectedPendingPaymentBalance = 0;

        Assert.Equal(expectedBalance, deserialized.Balance);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedNextExpiryBalance, deserialized.NextExpiryBalance);
        Assert.Equal(expectedNextExpiryDate, deserialized.NextExpiryDate);
        Assert.Equal(expectedPendingPaymentBalance, deserialized.PendingPaymentBalance);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditFetchBalanceByExternalIDResponse
        {
            Balance = 0,
            Currency = "currency",
            NextExpiryBalance = 0,
            NextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PendingPaymentBalance = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditFetchBalanceByExternalIDResponse
        {
            Balance = 0,
            Currency = "currency",
            NextExpiryBalance = 0,
            NextExpiryDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PendingPaymentBalance = 0,
        };

        CreditFetchBalanceByExternalIDResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
