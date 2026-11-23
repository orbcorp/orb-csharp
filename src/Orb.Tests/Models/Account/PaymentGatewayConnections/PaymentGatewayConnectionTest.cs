using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Account.PaymentGatewayConnections;

namespace Orb.Tests.Models.Account.PaymentGatewayConnections;

public class PaymentGatewayConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentGatewayConnection
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            ProviderType = PaymentGatewayConnectionProviderType.Stripe,
        };

        string expectedID = "id";
        string expectedBillingEntityID = "billing_entity_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalAccountID = "external_account_id";
        bool expectedIsDefault = true;
        ApiEnum<string, PaymentGatewayConnectionProviderType> expectedProviderType =
            PaymentGatewayConnectionProviderType.Stripe;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedExternalAccountID, model.ExternalAccountID);
        Assert.Equal(expectedIsDefault, model.IsDefault);
        Assert.Equal(expectedProviderType, model.ProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentGatewayConnection
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            ProviderType = PaymentGatewayConnectionProviderType.Stripe,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentGatewayConnection>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentGatewayConnection
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            ProviderType = PaymentGatewayConnectionProviderType.Stripe,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentGatewayConnection>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedBillingEntityID = "billing_entity_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalAccountID = "external_account_id";
        bool expectedIsDefault = true;
        ApiEnum<string, PaymentGatewayConnectionProviderType> expectedProviderType =
            PaymentGatewayConnectionProviderType.Stripe;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedExternalAccountID, deserialized.ExternalAccountID);
        Assert.Equal(expectedIsDefault, deserialized.IsDefault);
        Assert.Equal(expectedProviderType, deserialized.ProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentGatewayConnection
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            ProviderType = PaymentGatewayConnectionProviderType.Stripe,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentGatewayConnection
        {
            ID = "id",
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            ProviderType = PaymentGatewayConnectionProviderType.Stripe,
        };

        PaymentGatewayConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentGatewayConnectionProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(PaymentGatewayConnectionProviderType.Stripe)]
    [InlineData(PaymentGatewayConnectionProviderType.Adyen)]
    public void Validation_Works(PaymentGatewayConnectionProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentGatewayConnectionProviderType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentGatewayConnectionProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentGatewayConnectionProviderType.Stripe)]
    [InlineData(PaymentGatewayConnectionProviderType.Adyen)]
    public void SerializationRoundtrip_Works(PaymentGatewayConnectionProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentGatewayConnectionProviderType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentGatewayConnectionProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentGatewayConnectionProviderType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentGatewayConnectionProviderType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
