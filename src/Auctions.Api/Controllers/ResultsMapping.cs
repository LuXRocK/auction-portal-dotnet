using Microsoft.AspNetCore.Mvc;
using Auctions.Api.Domain;

namespace Auctions.Api.Controllers;

public static class ResultsMapping
{
    public static IActionResult ToHttp<T>(this ControllerBase controller, Result<T> result, Func<T, IActionResult>? onSuccess = null)
    {
        if(result.IsSuccess)
        {
            if(onSuccess != null)
            {
                return onSuccess(result.Value!);
            }
            else
            {
                return controller.Ok(result.Value);
            }
        }
        else if (result.Error == ErrorType.NotFound)
        {
            return controller.Problem(detail: result.Message, statusCode: StatusCodes.Status404NotFound);
        }
        else if (result.Error == ErrorType.Validation)
        {
            return controller.Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        else if (result.Error == ErrorType.Forbidden)
        {
            return controller.Problem(detail: result.Message, statusCode: StatusCodes.Status403Forbidden);
        }
        else if (result.Error == ErrorType.Conflict)
        {
            return controller.Problem(detail: result.Message, statusCode: StatusCodes.Status409Conflict);
        }
        else
        {
            return controller.Problem(detail: "An unexpected problem occurred", statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
