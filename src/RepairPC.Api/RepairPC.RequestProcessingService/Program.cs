using Microsoft.Extensions.Options;
using RepairPC.RequestProcessingService;
using RepairPC.RequestProcessingService.Interfaces;
using RepairPC.RequestProcessingService.Qwen;
using Serilog;
using Serilog.Formatting.Compact;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("ServiceName", "RepairPC.RequestProcessingService")
    .WriteTo.Console(new RenderedCompactJsonFormatter()));

builder.Services.AddOptions<QwenOptions>()
    .BindConfiguration(QwenOptions.SectionName)
    .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var url)
        && url.Scheme is "http" or "https", "Qwen:BaseUrl must be an HTTP or HTTPS URL.")
    .Validate(options => !string.IsNullOrWhiteSpace(options.ModelName), "Qwen:ModelName is required.")
    .ValidateOnStart();

builder.Services.AddHttpClient<IQuestionProcessingService, QwenService>((services, client) =>
{
    var options = services.GetRequiredService<IOptions<QwenOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromMinutes(5);
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();
