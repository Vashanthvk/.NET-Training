using EmployeeManagement.Api.Middleware;
using EmployeeManagement.Api.Services;
using EmployeeManagement.Api.Authorization;
using EmployeeManagement.Application;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Infrastructure;
using DotNetEnv;

Env.NoClobber().TraversePath().Load(Path.Combine(AppContext.BaseDirectory, ".env"));
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddEmployeeAuthorization();
builder.Services.AddApplication();
builder.Services.AddSingleton<IApplicationInfo>(new ApplicationInfo(
    builder.Configuration["Application:Name"] ?? "Employee Management API",
    builder.Environment.EnvironmentName));
builder.Services.AddTransient<IRequestIdGenerator, RequestIdGenerator>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
