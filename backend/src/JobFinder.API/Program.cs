using System.Text.Json.Serialization;
using JobFinder.API.Extensions;
using JobFinder.API.Middleware;
using JobFinder.Application;
using JobFinder.Infrastructure;
using JobFinder.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication();
builder.Services.AddRequestRateLimiting();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSwaggerWithJwt();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(); // Gives bare 401/403/404/429 responses a problem-details body too.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
    app.UseSecurityHeaders();
}

// In production the API also serves the built React app from wwwroot, so the browser sees a single origin.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter(); // After authentication, because AI requests are limited per user.
app.MapControllers();
app.MapHealthChecks("/health");
app.MapFallback("/api/{**path}", () => Results.NotFound()); // Otherwise unknown API addresses would answer with the web page.
app.MapFallbackToFile("index.html"); // React handles its own addresses, e.g. /jobs/5.

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<DbInitializer>().InitializeAsync();

app.Run();

public partial class Program;
