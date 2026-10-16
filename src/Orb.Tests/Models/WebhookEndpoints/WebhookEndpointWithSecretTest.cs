using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Models.WebhookEndpoints;

namespace Orb.Tests.Models.WebhookEndpoints;

public class WebhookEndpointWithSecretTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebhookEndpointWithSecret
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            Secret = "secret",
            Url = "url",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedEnabled = true;
        List<string> expectedEnabledEventTypes = ["string"];
        string expectedSecret = "secret";
        string expectedUrl = "url";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.NotNull(model.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, model.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], model.EnabledEventTypes[i]);
        }
        Assert.Equal(expectedSecret, model.Secret);
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebhookEndpointWithSecret
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            Secret = "secret",
            Url = "url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookEndpointWithSecret>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebhookEndpointWithSecret
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            Secret = "secret",
            Url = "url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookEndpointWithSecret>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedEnabled = true;
        List<string> expectedEnabledEventTypes = ["string"];
        string expectedSecret = "secret";
        string expectedUrl = "url";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.NotNull(deserialized.EnabledEventTypes);
        Assert.Equal(expectedEnabledEventTypes.Count, deserialized.EnabledEventTypes.Count);
        for (int i = 0; i < expectedEnabledEventTypes.Count; i++)
        {
            Assert.Equal(expectedEnabledEventTypes[i], deserialized.EnabledEventTypes[i]);
        }
        Assert.Equal(expectedSecret, deserialized.Secret);
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebhookEndpointWithSecret
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            Secret = "secret",
            Url = "url",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebhookEndpointWithSecret
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Enabled = true,
            EnabledEventTypes = ["string"],
            Secret = "secret",
            Url = "url",
        };

        WebhookEndpointWithSecret copied = new(model);

        Assert.Equal(model, copied);
    }
}
