using System;
using Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class BaseController : ControllerBase
{
    protected IActionResult HandleError<T>(Result<T> result)
    {
        return result.ErrorType switch
        {
            Domain.Enums.ErrorType.Validation => BadRequest(result),
            Domain.Enums.ErrorType.NotFound => NotFound(result),
            Domain.Enums.ErrorType.Conflict => Conflict(result),
            Domain.Enums.ErrorType.Unauthorized => Unauthorized(result),
            Domain.Enums.ErrorType.NoChange => Ok(result),
            _ => StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}
