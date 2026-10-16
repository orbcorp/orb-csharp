using System;
using System.Collections.Generic;
using System.Text.Json;
using Orb.Core;
using Orb.Exceptions;
using Orb.Models.Alerts;

namespace Orb.Tests.Models.Alerts;

public class AlertCreateForPlanParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AlertCreateForPlanParams
        {
            PlanID = "plan_id",
            Thresholds = [new(0)],
            Type = AlertCreateForPlanParamsType.UsageExceeded,
            Currency = "currency",
            GroupingKeys = ["string"],
            MetricID = "metric_id",
            PlanVersion = 0,
            PriceFilters =
            [
                new()
                {
                    Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
                    Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        string expectedPlanID = "plan_id";
        List<Threshold> expectedThresholds = [new(0)];
        ApiEnum<string, AlertCreateForPlanParamsType> expectedType =
            AlertCreateForPlanParamsType.UsageExceeded;
        string expectedCurrency = "currency";
        List<string> expectedGroupingKeys = ["string"];
        string expectedMetricID = "metric_id";
        long expectedPlanVersion = 0;
        List<AlertCreateForPlanParamsPriceFilter> expectedPriceFilters =
        [
            new()
            {
                Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
                Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
                Values = ["string"],
            },
        ];

        Assert.Equal(expectedPlanID, parameters.PlanID);
        Assert.Equal(expectedThresholds.Count, parameters.Thresholds.Count);
        for (int i = 0; i < expectedThresholds.Count; i++)
        {
            Assert.Equal(expectedThresholds[i], parameters.Thresholds[i]);
        }
        Assert.Equal(expectedType, parameters.Type);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.NotNull(parameters.GroupingKeys);
        Assert.Equal(expectedGroupingKeys.Count, parameters.GroupingKeys.Count);
        for (int i = 0; i < expectedGroupingKeys.Count; i++)
        {
            Assert.Equal(expectedGroupingKeys[i], parameters.GroupingKeys[i]);
        }
        Assert.Equal(expectedMetricID, parameters.MetricID);
        Assert.Equal(expectedPlanVersion, parameters.PlanVersion);
        Assert.NotNull(parameters.PriceFilters);
        Assert.Equal(expectedPriceFilters.Count, parameters.PriceFilters.Count);
        for (int i = 0; i < expectedPriceFilters.Count; i++)
        {
            Assert.Equal(expectedPriceFilters[i], parameters.PriceFilters[i]);
        }
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AlertCreateForPlanParams
        {
            PlanID = "plan_id",
            Thresholds = [new(0)],
            Type = AlertCreateForPlanParamsType.UsageExceeded,
        };

        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawBodyData.ContainsKey("currency"));
        Assert.Null(parameters.GroupingKeys);
        Assert.False(parameters.RawBodyData.ContainsKey("grouping_keys"));
        Assert.Null(parameters.MetricID);
        Assert.False(parameters.RawBodyData.ContainsKey("metric_id"));
        Assert.Null(parameters.PlanVersion);
        Assert.False(parameters.RawBodyData.ContainsKey("plan_version"));
        Assert.Null(parameters.PriceFilters);
        Assert.False(parameters.RawBodyData.ContainsKey("price_filters"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new AlertCreateForPlanParams
        {
            PlanID = "plan_id",
            Thresholds = [new(0)],
            Type = AlertCreateForPlanParamsType.UsageExceeded,

            Currency = null,
            GroupingKeys = null,
            MetricID = null,
            PlanVersion = null,
            PriceFilters = null,
        };

        Assert.Null(parameters.Currency);
        Assert.True(parameters.RawBodyData.ContainsKey("currency"));
        Assert.Null(parameters.GroupingKeys);
        Assert.True(parameters.RawBodyData.ContainsKey("grouping_keys"));
        Assert.Null(parameters.MetricID);
        Assert.True(parameters.RawBodyData.ContainsKey("metric_id"));
        Assert.Null(parameters.PlanVersion);
        Assert.True(parameters.RawBodyData.ContainsKey("plan_version"));
        Assert.Null(parameters.PriceFilters);
        Assert.True(parameters.RawBodyData.ContainsKey("price_filters"));
    }

    [Fact]
    public void Url_Works()
    {
        AlertCreateForPlanParams parameters = new()
        {
            PlanID = "plan_id",
            Thresholds = [new(0)],
            Type = AlertCreateForPlanParamsType.UsageExceeded,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://api.withorb.com/v1/alerts/plan_id/plan_id"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AlertCreateForPlanParams
        {
            PlanID = "plan_id",
            Thresholds = [new(0)],
            Type = AlertCreateForPlanParamsType.UsageExceeded,
            Currency = "currency",
            GroupingKeys = ["string"],
            MetricID = "metric_id",
            PlanVersion = 0,
            PriceFilters =
            [
                new()
                {
                    Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
                    Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
                    Values = ["string"],
                },
            ],
        };

        AlertCreateForPlanParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class AlertCreateForPlanParamsTypeTest : TestBase
{
    [Theory]
    [InlineData(AlertCreateForPlanParamsType.UsageExceeded)]
    [InlineData(AlertCreateForPlanParamsType.CostExceeded)]
    [InlineData(AlertCreateForPlanParamsType.SpendExceeded)]
    public void Validation_Works(AlertCreateForPlanParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertCreateForPlanParamsType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AlertCreateForPlanParamsType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AlertCreateForPlanParamsType.UsageExceeded)]
    [InlineData(AlertCreateForPlanParamsType.CostExceeded)]
    [InlineData(AlertCreateForPlanParamsType.SpendExceeded)]
    public void SerializationRoundtrip_Works(AlertCreateForPlanParamsType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertCreateForPlanParamsType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AlertCreateForPlanParamsType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class AlertCreateForPlanParamsPriceFilterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AlertCreateForPlanParamsPriceFilter
        {
            Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
            Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
            Values = ["string"],
        };

        ApiEnum<string, AlertCreateForPlanParamsPriceFilterField> expectedField =
            AlertCreateForPlanParamsPriceFilterField.PriceID;
        ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator> expectedOperator =
            AlertCreateForPlanParamsPriceFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, model.Field);
        Assert.Equal(expectedOperator, model.Operator);
        Assert.Equal(expectedValues.Count, model.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], model.Values[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AlertCreateForPlanParamsPriceFilter
        {
            Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
            Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
            Values = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AlertCreateForPlanParamsPriceFilter>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AlertCreateForPlanParamsPriceFilter
        {
            Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
            Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
            Values = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AlertCreateForPlanParamsPriceFilter>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, AlertCreateForPlanParamsPriceFilterField> expectedField =
            AlertCreateForPlanParamsPriceFilterField.PriceID;
        ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator> expectedOperator =
            AlertCreateForPlanParamsPriceFilterOperator.Includes;
        List<string> expectedValues = ["string"];

        Assert.Equal(expectedField, deserialized.Field);
        Assert.Equal(expectedOperator, deserialized.Operator);
        Assert.Equal(expectedValues.Count, deserialized.Values.Count);
        for (int i = 0; i < expectedValues.Count; i++)
        {
            Assert.Equal(expectedValues[i], deserialized.Values[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AlertCreateForPlanParamsPriceFilter
        {
            Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
            Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
            Values = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AlertCreateForPlanParamsPriceFilter
        {
            Field = AlertCreateForPlanParamsPriceFilterField.PriceID,
            Operator = AlertCreateForPlanParamsPriceFilterOperator.Includes,
            Values = ["string"],
        };

        AlertCreateForPlanParamsPriceFilter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AlertCreateForPlanParamsPriceFilterFieldTest : TestBase
{
    [Theory]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.PriceID)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.ItemID)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.PriceType)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.Currency)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.PricingUnitID)]
    public void Validation_Works(AlertCreateForPlanParamsPriceFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertCreateForPlanParamsPriceFilterField> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.PriceID)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.ItemID)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.PriceType)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.Currency)]
    [InlineData(AlertCreateForPlanParamsPriceFilterField.PricingUnitID)]
    public void SerializationRoundtrip_Works(AlertCreateForPlanParamsPriceFilterField rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertCreateForPlanParamsPriceFilterField> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterField>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterField>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class AlertCreateForPlanParamsPriceFilterOperatorTest : TestBase
{
    [Theory]
    [InlineData(AlertCreateForPlanParamsPriceFilterOperator.Includes)]
    [InlineData(AlertCreateForPlanParamsPriceFilterOperator.Excludes)]
    public void Validation_Works(AlertCreateForPlanParamsPriceFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<OrbInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AlertCreateForPlanParamsPriceFilterOperator.Includes)]
    [InlineData(AlertCreateForPlanParamsPriceFilterOperator.Excludes)]
    public void SerializationRoundtrip_Works(AlertCreateForPlanParamsPriceFilterOperator rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, AlertCreateForPlanParamsPriceFilterOperator>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
