using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToProblem(this ControllerBase controller, Error error)
    {
        return controller.Problem(
            statusCode: error.Status,
            title: error.Message,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = error.Code,
                ["traceId"] = controller.HttpContext.TraceIdentifier
            });
    }

    public static IActionResult ToProblem<T>(this ControllerBase controller, Result<T> result)
    {
        return controller.ToProblem(result.Error!);
    }
}