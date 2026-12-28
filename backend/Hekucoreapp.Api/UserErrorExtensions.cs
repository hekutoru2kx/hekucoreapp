using Hekucoreapp.Application.Interfaces;
using Hekucoreapp.Application.Resources;
using Hekucoreapp.Domain.Enums;
using Hekucoreapp.Domain.Exceptions;
using Hekucoreapp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using LogLevel = Hekucoreapp.Domain.Enums.LogLevel;

namespace Hekucoreapp.Api;

public static class UserErrorExtensions
{
    // The text a controller may show for a caught exception. The real cause is in the logs.
    public static string UserMessage(this ControllerBase controller, Exception exception) =>
        exception is IUserMessageException
            ? exception.Message
            : controller.HttpContext.RequestServices
                .GetRequiredService<IStringLocalizer<Messages>>()["UnexpectedError"];

    // Logs an exception caught by a controller. A mistake by the user (wrong password, duplicate
    // record) is a warning; anything else, including a save that failed for another reason, is an
    // error, so filtering the log viewer by Error shows only real failures.
    public static void LogCaught(this ICategoryLogger logger, string controllerName, Exception exception)
    {
        var isUserMistake = exception is IUserMessageException and not SaveFailedException { IsDuplicate: false };

        if (isUserMistake)
            logger.Log(LogCategory.Http, LogLevel.Warning, $"Request rejected in {controllerName}", exception);
        else
            logger.Log(LogCategory.Http, LogLevel.Error, $"Unhandled exception in {controllerName}", exception);
    }
}
