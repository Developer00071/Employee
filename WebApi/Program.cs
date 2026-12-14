using Application.Interfaces;
using Application.Servers;
using Infrastructure;
using Infrastructure.Auth;
using Serilog;
using WebApi.Extensions;
using WebApi.Middlewares;
using WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

var logDirectory = Path.Combine(builder.Environment.ContentRootPath, "logs");
Directory.CreateDirectory(logDirectory);

builder.Host.UseSerilog((_, loggerConfiguration) => loggerConfiguration
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        Path.Combine(logDirectory, "log-.txt"),
        rollingInterval: RollingInterval.Day));

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context => context.ModelState.ToValidationErrorResult();
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerWithJwt();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAppAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IDepartmentServer, DepartmentService>();
builder.Services.AddScoped<IEmployeeServer, EmployeeService>();
builder.Services.AddScoped<ILeaveRequestServer, LeaveRequestService>();
builder.Services.AddScoped<IPositionServer, PositionService>();

var app = builder.Build();

await app.Services.SeedIdentityAsync();


    app.UseSwagger();
    app.UseSwaggerUI();


app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


    app.Run();


   


