using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class CustomerPaymentGatewayConnectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerPaymentGatewayConnection
        {
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "provider_customer_id",
            ProviderType = ProviderType.Stripe,
        };

        string expectedBillingEntityID = "billing_entity_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalAccountID = "external_account_id";
        bool expectedIsDefault = true;
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        string expectedProviderCustomerID = "provider_customer_id";
        ApiEnum<string, ProviderType> expectedProviderType = ProviderType.Stripe;

        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedExternalAccountID, model.ExternalAccountID);
        Assert.Equal(expectedIsDefault, model.IsDefault);
        Assert.Equal(expectedPaymentGatewayConnectionID, model.PaymentGatewayConnectionID);
        Assert.Equal(expectedProviderCustomerID, model.ProviderCustomerID);
        Assert.Equal(expectedProviderType, model.ProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerPaymentGatewayConnection
        {
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "provider_customer_id",
            ProviderType = ProviderType.Stripe,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerPaymentGatewayConnection>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerPaymentGatewayConnection
        {
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "provider_customer_id",
            ProviderType = ProviderType.Stripe,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerPaymentGatewayConnection>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBillingEntityID = "billing_entity_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalAccountID = "external_account_id";
        bool expectedIsDefault = true;
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        string expectedProviderCustomerID = "provider_customer_id";
        ApiEnum<string, ProviderType> expectedProviderType = ProviderType.Stripe;

        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedExternalAccountID, deserialized.ExternalAccountID);
        Assert.Equal(expectedIsDefault, deserialized.IsDefault);
        Assert.Equal(expectedPaymentGatewayConnectionID, deserialized.PaymentGatewayConnectionID);
        Assert.Equal(expectedProviderCustomerID, deserialized.ProviderCustomerID);
        Assert.Equal(expectedProviderType, deserialized.ProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerPaymentGatewayConnection
        {
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "provider_customer_id",
            ProviderType = ProviderType.Stripe,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerPaymentGatewayConnection
        {
            BillingEntityID = "billing_entity_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalAccountID = "external_account_id",
            IsDefault = true,
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            ProviderCustomerID = "provider_customer_id",
            ProviderType = ProviderType.Stripe,
        };

        CustomerPaymentGatewayConnection copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProviderTypeTest : TestBase
{
    [Theory]
    [InlineData(ProviderType.Stripe)]
    [InlineData(ProviderType.Adyen)]
    public void Validation_Works(ProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProviderType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ProviderType.Stripe)]
    [InlineData(ProviderType.Adyen)]
    public void SerializationRoundtrip_Works(ProviderType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProviderType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProviderType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
