using ContactManager.API.ExceptionHandling;
using ContactManager.API.JsonConverter;
using ContactManager.Application;
using ContactManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
	.AddJsonOptions(options =>
	{
		options.JsonSerializerOptions.Converters.Add(new EmptyStringToNullableDateOnlyConverter());
	});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => 
	options.UseSqlite(connectionString));

builder.Services.AddApplicationServices();

builder.Services.AddExceptionHandler<FluentValidationExceptionHandler>();
builder.Services.AddExceptionHandler<EntityNotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<BusinessRuleExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
	options.AddPolicy("ClientPolicy", policy =>
	{
		policy.WithOrigins("http://localhost:55697")
			  .WithMethods("GET", "POST", "PUT", "DELETE")
			  .WithHeaders("Content-Type");
	});
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseExceptionHandler();

app.UseCors("ClientPolicy");
app.MapControllers();

app.Run();
