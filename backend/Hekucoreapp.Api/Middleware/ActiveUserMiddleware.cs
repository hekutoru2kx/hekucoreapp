using Hekucoreapp.Domain.Constants;
using Hekucoreapp.Infrastructure.Data;
using Hekucoreapp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Hekucoreapp.Api.Middleware;

public class ActiveUserMiddleware
{
    private readonly RequestDelegate _next;

    public ActiveUserMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserManager<ApplicationUser> userManager, HekucoreappDbContext db)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var user = await userManager.FindByIdAsync(userId);
                if (user == null || !user.IsActive)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsJsonAsync(new { message = "Account is deactivated." });
                    return;
                }

                // Cancelled from another device (a lost phone): it takes effect at once, without
                // waiting for the access token to expire.
                if (Guid.TryParse(context.User.FindFirstValue(DeviceClaims.SessionId), out var sessionId) &&
                    !await db.DeviceSessions.AnyAsync(s => s.Id == sessionId && s.UserId == userId && s.RevokedAt == null))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { message = "This device was signed out." });
                    return;
                }
            }
        }

        await _next(context);
    }
}