using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class PaymentMethodCreatedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentMethodCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodCreatedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodCreatedWebhookEventType.PaymentMethodCreated,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle> expectedPayloadStyle =
            PaymentMethodCreatedWebhookEventPayloadStyle.Expanded;
        PaymentMethod expectedPaymentMethod = new()
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, PaymentMethodCreatedWebhookEventType> expectedType =
            PaymentMethodCreatedWebhookEventType.PaymentMethodCreated;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedPaymentMethod, model.PaymentMethod);
        Assert.True(JsonElement.DeepEquals(expectedProperties, model.Properties));
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentMethodCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodCreatedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodCreatedWebhookEventType.PaymentMethodCreated,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentMethodCreatedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentMethodCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodCreatedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodCreatedWebhookEventType.PaymentMethodCreated,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentMethodCreatedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle> expectedPayloadStyle =
            PaymentMethodCreatedWebhookEventPayloadStyle.Expanded;
        PaymentMethod expectedPaymentMethod = new()
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };
        JsonElement expectedProperties = JsonSerializer.Deserialize<JsonElement>("{}");
        ApiEnum<string, PaymentMethodCreatedWebhookEventType> expectedType =
            PaymentMethodCreatedWebhookEventType.PaymentMethodCreated;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedPaymentMethod, deserialized.PaymentMethod);
        Assert.True(JsonElement.DeepEquals(expectedProperties, deserialized.Properties));
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentMethodCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodCreatedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodCreatedWebhookEventType.PaymentMethodCreated,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentMethodCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PaymentMethodCreatedWebhookEventPayloadStyle.Expanded,
            PaymentMethod = new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Default = true,
                ExternalPaymentMethodID = "external_payment_method_id",
                PaymentMethodType = PaymentMethodType.Card,
                ProviderType = "provider_type",
            },
            Properties = JsonSerializer.Deserialize<JsonElement>("{}"),
            Type = PaymentMethodCreatedWebhookEventType.PaymentMethodCreated,
        };

        PaymentMethodCreatedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentMethodCreatedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodCreatedWebhookEventPayloadStyle.Expanded)]
    [InlineData(PaymentMethodCreatedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(PaymentMethodCreatedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodCreatedWebhookEventPayloadStyle.Expanded)]
    [InlineData(PaymentMethodCreatedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(PaymentMethodCreatedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PaymentMethodTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        bool expectedDefault = true;
        string expectedExternalPaymentMethodID = "external_payment_method_id";
        ApiEnum<string, PaymentMethodType> expectedPaymentMethodType = PaymentMethodType.Card;
        string expectedProviderType = "provider_type";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedDefault, model.Default);
        Assert.Equal(expectedExternalPaymentMethodID, model.ExternalPaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, model.PaymentMethodType);
        Assert.Equal(expectedProviderType, model.ProviderType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentMethod>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentMethod>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        bool expectedDefault = true;
        string expectedExternalPaymentMethodID = "external_payment_method_id";
        ApiEnum<string, PaymentMethodType> expectedPaymentMethodType = PaymentMethodType.Card;
        string expectedProviderType = "provider_type";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedDefault, deserialized.Default);
        Assert.Equal(expectedExternalPaymentMethodID, deserialized.ExternalPaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, deserialized.PaymentMethodType);
        Assert.Equal(expectedProviderType, deserialized.ProviderType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PaymentMethod
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Default = true,
            ExternalPaymentMethodID = "external_payment_method_id",
            PaymentMethodType = PaymentMethodType.Card,
            ProviderType = "provider_type",
        };

        PaymentMethod copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentMethodTypeTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodType.Card)]
    [InlineData(PaymentMethodType.UsBankAccount)]
    [InlineData(PaymentMethodType.Link)]
    [InlineData(PaymentMethodType.AmazonPay)]
    [InlineData(PaymentMethodType.Crypto)]
    public void Validation_Works(PaymentMethodType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodType.Card)]
    [InlineData(PaymentMethodType.UsBankAccount)]
    [InlineData(PaymentMethodType.Link)]
    [InlineData(PaymentMethodType.AmazonPay)]
    [InlineData(PaymentMethodType.Crypto)]
    public void SerializationRoundtrip_Works(PaymentMethodType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PaymentMethodType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PaymentMethodCreatedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(PaymentMethodCreatedWebhookEventType.PaymentMethodCreated)]
    public void Validation_Works(PaymentMethodCreatedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodCreatedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentMethodCreatedWebhookEventType.PaymentMethodCreated)]
    public void SerializationRoundtrip_Works(PaymentMethodCreatedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentMethodCreatedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PaymentMethodCreatedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
