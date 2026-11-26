using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentManagementApi.Middleware;
using StudentManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the dependency injection container
builder.Services.AddControllers();
builder.Services.AddSingleton<IStudentService, StudentService>();

var app = builder.Build();

// 2. Configure the HTTP Request Pipeline (Middleware Architecture)
// Custom Middleware 1: Global centralized exception handling
app.UseMiddleware<GlobalExceptionMiddleware>();

// Custom Middleware 2: HTTP request logging and response time measurement
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

// Enable serving default files (index.html) and static test client assets
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

// Map REST API Controller routes
app.MapControllers();

app.Run();
