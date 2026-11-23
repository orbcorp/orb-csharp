using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Customers.PaymentGatewayConnections;

namespace Orb.Tests.Models.Customers.PaymentGatewayConnections;

public class PaymentGatewayConnectionUpdateByExternalIDParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault.True,
            ProviderCustomerID = "x",
        };

        string expectedExternalCustomerID = "external_customer_id";
        string expectedPaymentGatewayConnectionID = "payment_gateway_connection_id";
        ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault> expectedIsDefault =
            PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault.True;
        string expectedProviderCustomerID = "x";

        Assert.Equal(expectedExternalCustomerID, parameters.ExternalCustomerID);
        Assert.Equal(expectedPaymentGatewayConnectionID, parameters.PaymentGatewayConnectionID);
        Assert.Equal(expectedIsDefault, parameters.IsDefault);
        Assert.Equal(expectedProviderCustomerID, parameters.ProviderCustomerID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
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
        var parameters = new PaymentGatewayConnectionUpdateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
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
        PaymentGatewayConnectionUpdateByExternalIDParams parameters = new()
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.withorb.com/v1/customers/external_customer_id/external_customer_id/payment_gateway_connections/payment_gateway_connection_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentGatewayConnectionUpdateByExternalIDParams
        {
            ExternalCustomerID = "external_customer_id",
            PaymentGatewayConnectionID = "payment_gateway_connection_id",
            IsDefault = PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault.True,
            ProviderCustomerID = "x",
        };

        PaymentGatewayConnectionUpdateByExternalIDParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class PaymentGatewayConnectionUpdateByExternalIDParamsIsDefaultTest : TestBase
{
    [Theory]
    [InlineData(PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault.True)]
    public void Validation_Works(PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault.True)]
    public void SerializationRoundtrip_Works(
        PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<bool, PaymentGatewayConnectionUpdateByExternalIDParamsIsDefault>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
