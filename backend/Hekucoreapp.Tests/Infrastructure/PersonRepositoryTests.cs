using Hekucoreapp.Application.Resources;
using Hekucoreapp.Domain.Entities;
using Hekucoreapp.Domain.Models;
using Hekucoreapp.Infrastructure.Data;
using Hekucoreapp.Infrastructure.Logging;
using Hekucoreapp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Hekucoreapp.Tests.Infrastructure;

public class PersonRepositoryTests
{
    private static HekucoreappDbContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<HekucoreappDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, "seed-user") },
                    "TestAuth"))
            }
        };

        return new HekucoreappDbContext(options, accessor, NullCategoryLogger.Instance);
    }

    private static PersonRepository CreateRepository(HekucoreappDbContext context) =>
        new(context, Mock.Of<IStringLocalizer<Messages>>());

    // Five people share a last name and are inserted out of Id order. Paging through them two
    // at a time must show each exactly once, in a stable order — without a unique tie-breaker
    // the order of tied rows is undefined and a row can appear on two pages or on none.
    [Theory]
    [InlineData("asc", new[] { 1, 2, 3, 4, 5 })]
    [InlineData("desc", new[] { 5, 4, 3, 2, 1 })]
    public async Task GetPersonsAsync_Pages_Through_Tied_Sort_Values_Without_Duplicates_Or_Gaps(string direction, int[] expectedIds)
    {
        var dbName = nameof(GetPersonsAsync_Pages_Through_Tied_Sort_Values_Without_Duplicates_Or_Gaps) + direction;
        await using (var seedContext = CreateContext(dbName))
        {
            foreach (var id in new[] { 4, 2, 5, 1, 3 })
                seedContext.Persons.Add(new Person { Id = id, FirstName = $"P{id}", LastName = "Same" });
            await seedContext.SaveChangesAsync();
        }

        await using var context = CreateContext(dbName);
        var repository = CreateRepository(context);

        var seen = new List<int>();
        for (var page = 1; page <= 3; page++)
        {
            var result = await repository.GetPersonsAsync(new PersonListQuery
            {
                Page = page, PageSize = 2, SortBy = "lastname", SortDirection = direction
            });
            seen.AddRange(result.Items.Select(p => p.Id));
        }

        Assert.Equal(expectedIds, seen);
    }
}
