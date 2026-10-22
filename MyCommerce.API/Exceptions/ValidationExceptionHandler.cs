
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace MyCommerce.API.Exceptions;

public class ValidationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        var errors = validationException.Errors
            .Select(error => new
            {
                field = error.PropertyName,
                message = error.ErrorMessage
            })
            .ToList();

        httpContext.Response.StatusCode =
            StatusCodes.Status400BadRequest;

        await httpContext.Response.WriteAsJsonAsync(
            new { errors },
            cancellationToken);

        return true;
    }
}
