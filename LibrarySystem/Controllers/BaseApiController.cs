using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Filters;
using LibrarySystem.Results;

namespace LibrarySystem.Controllers
{
    // Every controller inherits the filters + the Result => HTTP status code mapping
    [ApiController]
    [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
    [ServiceFilter(typeof(ActionTimingFilter))]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult HandleResult(Result result)
            => result.IsSuccess ? Ok(result) : HandleFailure(result);

        protected IActionResult HandleCreatedResult(Result result)
            => result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result) : HandleFailure(result);

        private IActionResult HandleFailure(Result result)
            => result.ErrorType switch
            {
                ErrorType.NotFound => NotFound(result),
                ErrorType.Conflict => Conflict(result),
                _ => BadRequest(result)
            };
    }
}
