using ContactManager.Core.Common.Extentions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace ContactManager.API.ExceptionHandling;

public class FluentValidationExceptionHandler : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		if (exception is not ValidationException validationException)
		{
			return false;
		}

		httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

		var errors = validationException.Errors
			.GroupBy(x => x.PropertyName)
			.ToDictionary(
				g => g.Key.FirstCharToLower(),
				g => g.Select(g => g.ErrorMessage).ToArray()
			);

		var problemDetails = new ProblemDetails
		{
			StatusCode = StatusCodes.Status400BadRequest,
			Title = "Ошибка валидации данных",
			Message = "Ошибка валидации данных",
			Details = errors,
		};

		await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
		return true;
	}
}
