using System.Diagnostics;
using RepairPC.Api.Middleware;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(config => config
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ServiceName", "RepairPC.Api")
    .WriteTo.Console(new RenderedCompactJsonFormatter()));

builder.Services.AddServices(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] =
            Activity.Current?.TraceId.ToString() ?? context.HttpContext.TraceIdentifier;
});
builder.Services.AddOpenApi();

var app = builder.Build();

app.EnsureDbCreating();

app.UseSerilogRequestLogging(options =>
{
    options.GetLevel = (context, _, exception) => (exception, context.Response.StatusCode) switch
    {
        (not null, _) or (_, >= 500) => LogEventLevel.Error,
        (_, >= 400) => LogEventLevel.Warning,
        _ => LogEventLevel.Information
    };
});
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
