using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CleanArch.Api.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if(context.Exception is FluentValidation.ValidationException validationException)
            {
                var errors = validationException.Errors
                    .Select(error => $"{error.PropertyName}: {error.ErrorMessage}")
                    .ToList();
                var result = new ObjectResult(new { Errors = errors })
                {
                    StatusCode = 400
                };
                context.Result = result;
                context.ExceptionHandled = true;
            }
            else if(context.Exception is ArgumentException || context.Exception is KeyNotFoundException)
            {
                context.Result = new NotFoundObjectResult(new { error = context.Exception.Message });
                context.ExceptionHandled = true;
            }
            else if(context.Exception is HttpRequestException)
            {
                context.Result = new StatusCodeResult(StatusCodes.Status500InternalServerError);
                context.ExceptionHandled = true;
            }
            else if (context.Exception is UnauthorizedAccessException)
            {
                context.Result = new UnauthorizedObjectResult(new { error = context.Exception.Message });
                context.ExceptionHandled = true;
            }
            else if (context.Exception is InvalidOperationException)
            {
                context.Result = new BadRequestObjectResult(new { error = context.Exception.Message });
                context.ExceptionHandled = true;
            }
        }
    }
}
