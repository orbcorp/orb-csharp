using System;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Webhooks;

namespace Orb.Tests.Models.Webhooks;

public class PlanVersionCreatedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanVersionCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanVersionCreatedWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new()
            {
                PlanVersionDescription = "plan_version_description",
                PlanVersionNumber = 0,
            },
            Type = PlanVersionCreatedWebhookEventType.PlanVersionCreated,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle> expectedPayloadStyle =
            PlanVersionCreatedWebhookEventPayloadStyle.Expanded;
        PlanVersionCreatedWebhookEventPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        PlanVersionCreatedWebhookEventProperties expectedProperties = new()
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };
        ApiEnum<string, PlanVersionCreatedWebhookEventType> expectedType =
            PlanVersionCreatedWebhookEventType.PlanVersionCreated;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPayloadStyle, model.PayloadStyle);
        Assert.Equal(expectedPlan, model.Plan);
        Assert.Equal(expectedProperties, model.Properties);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanVersionCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanVersionCreatedWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new()
            {
                PlanVersionDescription = "plan_version_description",
                PlanVersionNumber = 0,
            },
            Type = PlanVersionCreatedWebhookEventType.PlanVersionCreated,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanVersionCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanVersionCreatedWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new()
            {
                PlanVersionDescription = "plan_version_description",
                PlanVersionNumber = 0,
            },
            Type = PlanVersionCreatedWebhookEventType.PlanVersionCreated,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle> expectedPayloadStyle =
            PlanVersionCreatedWebhookEventPayloadStyle.Expanded;
        PlanVersionCreatedWebhookEventPlan expectedPlan = new()
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };
        PlanVersionCreatedWebhookEventProperties expectedProperties = new()
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };
        ApiEnum<string, PlanVersionCreatedWebhookEventType> expectedType =
            PlanVersionCreatedWebhookEventType.PlanVersionCreated;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPayloadStyle, deserialized.PayloadStyle);
        Assert.Equal(expectedPlan, deserialized.Plan);
        Assert.Equal(expectedProperties, deserialized.Properties);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanVersionCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanVersionCreatedWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new()
            {
                PlanVersionDescription = "plan_version_description",
                PlanVersionNumber = 0,
            },
            Type = PlanVersionCreatedWebhookEventType.PlanVersionCreated,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanVersionCreatedWebhookEvent
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayloadStyle = PlanVersionCreatedWebhookEventPayloadStyle.Expanded,
            Plan = new()
            {
                ID = "m2t5akQeh2obwxeU",
                ExternalPlanID = "m2t5akQeh2obwxeU",
                Name = "Example plan",
                BillingEntityID = "billing_entity_id",
            },
            Properties = new()
            {
                PlanVersionDescription = "plan_version_description",
                PlanVersionNumber = 0,
            },
            Type = PlanVersionCreatedWebhookEventType.PlanVersionCreated,
        };

        PlanVersionCreatedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanVersionCreatedWebhookEventPayloadStyleTest : TestBase
{
    [Theory]
    [InlineData(PlanVersionCreatedWebhookEventPayloadStyle.Expanded)]
    [InlineData(PlanVersionCreatedWebhookEventPayloadStyle.Standard)]
    public void Validation_Works(PlanVersionCreatedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PlanVersionCreatedWebhookEventPayloadStyle.Expanded)]
    [InlineData(PlanVersionCreatedWebhookEventPayloadStyle.Standard)]
    public void SerializationRoundtrip_Works(PlanVersionCreatedWebhookEventPayloadStyle rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionCreatedWebhookEventPayloadStyle>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PlanVersionCreatedWebhookEventPlanTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedExternalPlanID, model.ExternalPlanID);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBillingEntityID, model.BillingEntityID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEventPlan>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEventPlan>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "m2t5akQeh2obwxeU";
        string expectedExternalPlanID = "m2t5akQeh2obwxeU";
        string expectedName = "Example plan";
        string expectedBillingEntityID = "billing_entity_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedExternalPlanID, deserialized.ExternalPlanID);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBillingEntityID, deserialized.BillingEntityID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
        };

        Assert.Null(model.BillingEntityID);
        Assert.False(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",

            BillingEntityID = null,
        };

        Assert.Null(model.BillingEntityID);
        Assert.True(model.RawData.ContainsKey("billing_entity_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",

            BillingEntityID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanVersionCreatedWebhookEventPlan
        {
            ID = "m2t5akQeh2obwxeU",
            ExternalPlanID = "m2t5akQeh2obwxeU",
            Name = "Example plan",
            BillingEntityID = "billing_entity_id",
        };

        PlanVersionCreatedWebhookEventPlan copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanVersionCreatedWebhookEventPropertiesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PlanVersionCreatedWebhookEventProperties
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };

        string expectedPlanVersionDescription = "plan_version_description";
        long expectedPlanVersionNumber = 0;

        Assert.Equal(expectedPlanVersionDescription, model.PlanVersionDescription);
        Assert.Equal(expectedPlanVersionNumber, model.PlanVersionNumber);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PlanVersionCreatedWebhookEventProperties
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEventProperties>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PlanVersionCreatedWebhookEventProperties
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PlanVersionCreatedWebhookEventProperties>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedPlanVersionDescription = "plan_version_description";
        long expectedPlanVersionNumber = 0;

        Assert.Equal(expectedPlanVersionDescription, deserialized.PlanVersionDescription);
        Assert.Equal(expectedPlanVersionNumber, deserialized.PlanVersionNumber);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PlanVersionCreatedWebhookEventProperties
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PlanVersionCreatedWebhookEventProperties
        {
            PlanVersionDescription = "plan_version_description",
            PlanVersionNumber = 0,
        };

        PlanVersionCreatedWebhookEventProperties copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PlanVersionCreatedWebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(PlanVersionCreatedWebhookEventType.PlanVersionCreated)]
    public void Validation_Works(PlanVersionCreatedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanVersionCreatedWebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PlanVersionCreatedWebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PlanVersionCreatedWebhookEventType.PlanVersionCreated)]
    public void SerializationRoundtrip_Works(PlanVersionCreatedWebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PlanVersionCreatedWebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionCreatedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PlanVersionCreatedWebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, PlanVersionCreatedWebhookEventType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
