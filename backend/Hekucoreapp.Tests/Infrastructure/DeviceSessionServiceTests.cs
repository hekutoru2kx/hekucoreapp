using Hekucoreapp.Application.Resources;
using Hekucoreapp.Domain.Entities;
using Hekucoreapp.Domain.Exceptions;
using Hekucoreapp.Domain.Interfaces;
using Hekucoreapp.Domain.Models;
using Hekucoreapp.Infrastructure.Data;
using Hekucoreapp.Infrastructure.Identity;
using Hekucoreapp.Infrastructure.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Moq;
using Xunit;

namespace Hekucoreapp.Tests.Infrastructure;

public class DeviceSessionServiceTests
{
    private readonly string _database = Guid.NewGuid().ToString();

    // Every call uses its own context, like separate requests.
    private HekucoreappDbContext CreateContext() => new(
        new DbContextOptionsBuilder<HekucoreappDbContext>().UseInMemoryDatabase(_database).Options, new HttpContextAccessor(), NullCategoryLogger.Instance);

    private DeviceSessionService Service()
    {
        var localizer = new Mock<IStringLocalizer<Messages>>();
        localizer.Setup(l => l[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
        var auth = new Mock<IAuthService>();
        auth.Setup(a => a.IssueForDeviceAsync(It.IsAny<string>(), It.IsAny<Guid>()))
            .ReturnsAsync((string userId, Guid id) => new AuthResult { UserId = userId, Token = $"access {id}" });
        return new(CreateContext(), auth.Object, localizer.Object, NullCategoryLogger.Instance);
    }

    private async Task<string> SignInAsync(string userId = "ana")
    {
        await using var context = CreateContext();
        if (!await context.Users.AnyAsync(u => u.Id == userId))
        {
            context.Users.Add(new ApplicationUser { Id = userId, UserName = userId, IsActive = true });
            await context.SaveChangesAsync();
        }
        return (await Service().StartAsync(userId, "Pixel 9")).RefreshToken!;
    }

    private async Task<string> RefreshAsync(string token) => (await Service().RefreshAsync(token)).RefreshToken!;

    private Task AssertEndedAsync(string token) => Assert.ThrowsAsync<DeviceSessionEndedException>(() => RefreshAsync(token));

    private async Task ChangeSessionAsync(Action<DeviceSession> change)
    {
        await using var context = CreateContext();
        change(await context.DeviceSessions.SingleAsync());
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task The_Token_Changes_On_Every_Use_And_Is_Never_Stored()
    {
        var first = await SignInAsync();
        var second = await RefreshAsync(first);
        var third = await RefreshAsync(second);

        Assert.Equal(3, new[] { first, second, third }.Distinct().Count());
        await using var context = CreateContext();
        var stored = await context.DeviceSessions.SingleAsync();
        Assert.DoesNotContain(stored.TokenHash, third);
        Assert.DoesNotContain(stored.PreviousTokenHash!, second);
    }

    [Fact]
    public async Task A_Lost_Answer_Does_Not_Sign_The_Phone_Out()
    {
        var token = await SignInAsync();
        await RefreshAsync(token);
        await RefreshAsync(token);
        var received = await RefreshAsync(token);

        await RefreshAsync(received);
    }

    [Fact]
    public async Task Using_An_Old_Token_Ends_The_Session_For_Everyone()
    {
        var stolen = await SignInAsync();
        var second = await RefreshAsync(stolen);
        var third = await RefreshAsync(second);

        await AssertEndedAsync(stolen);
        await AssertEndedAsync(third);
        Assert.Empty(await Service().GetActiveAsync("ana"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("00000000000000000000000000000001.abc")]
    public Task An_Unknown_Token_Is_Refused(string token) => AssertEndedAsync(token);

    [Fact]
    public async Task An_Unused_Session_Expires_And_Using_It_Extends_It()
    {
        var token = await SignInAsync();
        await ChangeSessionAsync(s => s.ExpiresAt = DateTime.UtcNow.AddMinutes(1));
        token = await RefreshAsync(token);
        await ChangeSessionAsync(s => Assert.True(s.ExpiresAt > DateTime.UtcNow.AddDays(89)));

        await ChangeSessionAsync(s => s.ExpiresAt = DateTime.UtcNow.AddMinutes(-1));
        await AssertEndedAsync(token);
        Assert.Empty(await Service().GetActiveAsync("ana"));
    }

    [Fact]
    public async Task Only_The_Owner_Can_Sign_A_Phone_Out()
    {
        var token = await SignInAsync();
        var session = Assert.Single(await Service().GetActiveAsync("ana"));
        Assert.Equal("Pixel 9", session.DeviceName);
        Assert.Empty(await Service().GetActiveAsync("luis"));

        await Service().RevokeAsync("luis", session.Id);
        token = await RefreshAsync(token);
        await Service().RevokeAsync("ana", session.Id);
        await AssertEndedAsync(token);
    }

    [Fact]
    public async Task Changing_The_Password_Signs_Out_All_Of_The_Users_Phones()
    {
        var (first, second, other) = (await SignInAsync(), await SignInAsync(), await SignInAsync("luis"));
        await using (var context = CreateContext()) await context.RevokeDeviceSessionsAsync("ana");

        await AssertEndedAsync(first);
        await AssertEndedAsync(second);
        await RefreshAsync(other);
    }

    [Fact]
    public async Task A_Deactivated_User_Gets_No_New_Access()
    {
        var token = await SignInAsync();
        await using (var context = CreateContext())
        {
            (await context.Users.SingleAsync()).IsActive = false;
            await context.SaveChangesAsync();
        }
        await AssertEndedAsync(token);
    }
}
