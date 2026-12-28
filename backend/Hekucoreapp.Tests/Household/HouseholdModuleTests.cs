using System.Collections;
using System.Globalization;
using System.Resources;
using Hekucoreapp.Application.Household;
using Hekucoreapp.Domain.Catalogs;
using Hekucoreapp.Domain.Enums.Permissions;
using Xunit;

namespace Hekucoreapp.Tests.Household;

public class HouseholdModuleTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("True", true)]
    [InlineData("false", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Ledger_Permissions_Need_The_Setting(string? setting, bool expected) =>
        Assert.Equal(expected, OptionalModuleCatalog.IsEnabled(nameof(LedgerPermission), _ => setting));

    [Fact]
    public void Other_Permissions_Are_Never_Switched_Off() =>
        Assert.True(OptionalModuleCatalog.IsEnabled(nameof(PersonsPermission), _ => "false"));

    [Fact]
    public void Every_Message_Exists_In_Both_Languages()
    {
        var resources = new ResourceManager(typeof(HouseholdMessages));
        string[] Keys(string culture) => resources
            .GetResourceSet(CultureInfo.GetCultureInfo(culture), createIfNotExists: true, tryParents: false)!
            .Cast<DictionaryEntry>().Select(e => (string)e.Key).Order().ToArray();

        Assert.NotEmpty(Keys(""));
        Assert.Equal(Keys(""), Keys("es"));
    }
}
