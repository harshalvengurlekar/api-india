using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Data.Geography;

namespace ApiIndia.Tests;

public class ContractEqualityTests
{
    [Fact]
    public void Responses_built_from_equal_data_are_equal()
    {
        var first = VillageResponse.FromVillage(NewVillage("Vengurle"));
        var second = VillageResponse.FromVillage(NewVillage("Vengurle"));

        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void A_different_item_in_a_list_makes_responses_unequal()
    {
        var first = VillageResponse.FromVillage(NewVillage("Vengurle"));
        var second = VillageResponse.FromVillage(NewVillage("Vengurla"));

        Assert.True(first != second);
    }

    [Fact]
    public void Pages_with_equal_items_are_equal()
    {
        var first = PagedResponse<VillageResponse>.Create(
            [VillageResponse.FromVillage(NewVillage("Vengurle"))], new PageQuery(), 1);
        var second = PagedResponse<VillageResponse>.Create(
            [VillageResponse.FromVillage(NewVillage("Vengurle"))], new PageQuery(), 1);

        Assert.True(first == second);
    }

    // Each call makes its own alias array, so these tests cannot pass by sharing one.
    private static Village NewVillage(string alias)
    {
        return new Village
        {
            Code = 1, SubDistrictCode = 2, Name = "Test", Aliases = [alias],
            SourceUrl = "test", FetchedAt = default, LastVerifiedAt = default
        };
    }
}
