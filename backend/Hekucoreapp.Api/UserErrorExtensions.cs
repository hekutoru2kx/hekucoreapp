using Hekucoreapp.Application.Resources;
using Hekucoreapp.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Hekucoreapp.Api;

public static class UserErrorExtensions
{
    // The text a controller may show for a caught exception. The real cause is in the logs.
    public static string UserMessage(this ControllerBase controller, Exception exception) =>
        exception is IUserMessageException
            ? exception.Message
            : controller.HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<Messages>>()["UnexpectedError"];
}
