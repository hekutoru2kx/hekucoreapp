using System.Security.Claims;
using Hekucoreapp.Application.Household;
using Hekucoreapp.Infrastructure.Data;
using Hekucoreapp.Infrastructure.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Moq;

namespace Hekucoreapp.Tests.Household;

internal static class HouseholdTest
{
    // A message is its own key here, so a test can tell the errors apart.
    public static readonly IStringLocalizer<HouseholdMessages> Localizer = CreateLocalizer();

    private static IStringLocalizer<HouseholdMessages> CreateLocalizer()
    {
        var mock = new Mock<IStringLocalizer<HouseholdMessages>>();
        mock.Setup(l => l[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
        mock.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()]).Returns((string key, object[] _) => new LocalizedString(key, key));
        return mock.Object;
    }

    public static HekucoreappDbContext CreateContext(string database)
    {
        var context = new HekucoreappDbContext(
            new DbContextOptionsBuilder<HekucoreappDbContext>().UseInMemoryDatabase(database).Options,
            new HttpContextAccessor
            {
                HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity([new(ClaimTypes.NameIdentifier, "user")], "Test")) }
            },
            NullCategoryLogger.Instance);
        context.Database.EnsureCreated();
        return context;
    }
}
