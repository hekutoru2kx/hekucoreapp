using Hekucoreapp.Application.Resources;
using Hekucoreapp.Domain.Entities;
using Hekucoreapp.Infrastructure.Data;
using Hekucoreapp.Infrastructure.Identity;
using Hekucoreapp.Infrastructure.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Moq;
using Xunit;

namespace Hekucoreapp.Tests.Infrastructure;

public class UserRoleRepositoryTests
{
    // ExpiresAt is the start of the chosen day; the role works until that day ends.
    [Theory]
    [InlineData(-23, true)]
    [InlineData(-25, false)]
    public async Task A_Role_Works_Until_The_End_Of_Its_Expiry_Day(int expiryDayStartedHoursAgo, bool active)
    {
        await using var context = new HekucoreappDbContext(
            new DbContextOptionsBuilder<HekucoreappDbContext>()
                .UseInMemoryDatabase(nameof(A_Role_Works_Until_The_End_Of_Its_Expiry_Day) + active).Options,
            new HttpContextAccessor(), NullCategoryLogger.Instance);
        context.Roles.Add(new IdentityRole("Editor") { Id = "role-editor" });
        context.UserRoleAssignments.Add(new UserRole
        {
            UserId = "user-1", RoleId = "role-editor", ExpiresAt = DateTime.UtcNow.AddHours(expiryDayStartedHoursAgo)
        });
        await context.SaveChangesAsync();
        var repository = new UserRoleRepository(context, null!, Mock.Of<IStringLocalizer<Messages>>());

        Assert.Equal(active, (await repository.GetActiveRoleNamesAsync("user-1")).Contains("Editor"));
    }
}
