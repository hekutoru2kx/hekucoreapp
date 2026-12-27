using Hekucoreapp.Domain.Entities;
using Hekucoreapp.Infrastructure.Data;
using Hekucoreapp.Infrastructure.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Hekucoreapp.Tests.Infrastructure;

public class DateColumnMappingTests
{
    // The in-memory provider accepts any DateTime, so only the PostgreSQL model shows this. No
    // connection is opened: building the model doesn't need one.
    [Fact]
    public void Birthday_Accepts_A_Date_Without_Time_Zone()
    {
        using var context = new HekucoreappDbContext(
            new DbContextOptionsBuilder<HekucoreappDbContext>().UseNpgsql("Host=unused").Options,
            new HttpContextAccessor(), NullCategoryLogger.Instance);

        var birthday = context.Model.FindEntityType(typeof(Person))!.FindProperty(nameof(Person.Birthday))!;

        Assert.Equal("timestamp without time zone", birthday.GetColumnType());
    }
}
