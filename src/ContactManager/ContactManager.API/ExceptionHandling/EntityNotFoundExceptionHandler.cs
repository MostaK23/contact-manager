using ContactManager.Core.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace ContactManager.API.ExceptionHandling;

public class EntityNotFoundExceptionHandler : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		if (exception is not EntityNotFoundException)
		{
			return false;
		}

		httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

		var problemDetails = new ProblemDetails
		{
			StatusCode = StatusCodes.Status404NotFound,
			Title = "Ресурс не найден",
			Message = exception.Message,
		};

		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
		return true;
	}
}
