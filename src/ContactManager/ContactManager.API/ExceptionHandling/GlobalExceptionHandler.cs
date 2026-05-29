using Microsoft.AspNetCore.Diagnostics;

namespace ContactManager.API.ExceptionHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		var problemDetails = new ProblemDetails
		{
			StatusCode = StatusCodes.Status500InternalServerError,
			Title = "Ошибка на сервере",
			Message = exception.Message
		};

		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
		return true;
	}
}
