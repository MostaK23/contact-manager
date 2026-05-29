namespace ContactManager.API.ExceptionHandling;

public class ProblemDetails
{
	public int StatusCode { get; set; }
	public string Title { get; set; } = null!;
	public string Message { get; set; } = null!;
	public object? Details { get; set; }
}
