using System.Threading.Tasks;
using Orb.Models.DimensionalPriceGroups.Prices;

namespace Orb.Tests.Services.DimensionalPriceGroups;

public class PriceServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var price = await this.client.DimensionalPriceGroups.Prices.Create(
            "dimensional_price_group_id",
            new()
            {
                Cadence = Cadence.OneTime,
                Currency = "USD",
                ItemID = "item_id",
                ModelType = ModelType.Unit,
                Prices =
                [
                    new()
                    {
                        Amounts = [0],
                        DimensionValues = ["string"],
                        Name = "name",
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
        price.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.DimensionalPriceGroups.Prices.List(
            "dimensional_price_group_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
