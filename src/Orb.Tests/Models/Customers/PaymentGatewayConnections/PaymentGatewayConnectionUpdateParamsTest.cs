using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateParams
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = IsDefault.True,
            ProviderCustomerID = "x",
        };

        string expectedCustomerID = "customer_id";
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        ApiEnum<bool, IsDefault> expectedIsDefault = IsDefault.True;
        string expectedProviderCustomerID = "x";

        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
        Assert.Equal(expectedIsDefault, parameters.IsDefault);
        Assert.Equal(expectedProviderCustomerID, parameters.ProviderCustomerID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateParams
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        Assert.Null(parameters.IsDefault);
        Assert.False(parameters.RawBodyData.ContainsKey("is_default"));
        Assert.Null(parameters.ProviderCustomerID);
        Assert.False(parameters.RawBodyData.ContainsKey("provider_customer_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateParams
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",

            IsDefault = null,
            ProviderCustomerID = null,
        };

        Assert.Null(parameters.IsDefault);
        Assert.True(parameters.RawBodyData.ContainsKey("is_default"));
        Assert.Null(parameters.ProviderCustomerID);
        Assert.True(parameters.RawBodyData.ContainsKey("provider_customer_id"));
    }

    [Fact]
    public void Url_Works()
    {
        PaymentGatewayConnectionUpdateParams parameters = new()
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/customer_id/payment_gateway_connections/payment_gateway_connection_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateParams
        {
            CustomerID = "customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = IsDefault.True,
            ProviderCustomerID = "x",
        };

        PaymentGatewayConnectionUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class IsDefaultTest : TestBase
{
    [Theory]
    [InlineData(IsDefault.True)]
    public void Validation_Works(IsDefault rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<bool, IsDefault> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<bool, IsDefault>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(IsDefault.True)]
    public void SerializationRoundtrip_Works(IsDefault rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<bool, IsDefault> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<bool, IsDefault>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<bool, IsDefault>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<bool, IsDefault>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
