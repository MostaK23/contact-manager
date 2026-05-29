using ContactManager.Core.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace ContactManager.API.ExceptionHandling;

public class BusinessRuleExceptionHandler : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		if (exception is not BusinessRuleException)
		{
			return false;
		}

		httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

		var problemDetails = new ProblemDetails
		{
			StatusCode = StatusCodes.Status409Conflict,
			Title = "Конфликт бизнес логики",
			Message = exception.Message,
		};

		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
		return true;
	}
}
