using Microsoft.Extensions.Options;
using Minio;
using RepairPC.RequestProcessingService.Interfaces;
using RepairPC.RequestProcessingService.Qwen;
using Serilog;
using Serilog.Formatting.Compact;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSerilog(this IServiceCollection services, IConfiguration configuration)
    {
        return services.AddSerilog((services, logger) => logger
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("ServiceName", "RepairPC.RequestProcessingService")
            .WriteTo.Console(new RenderedCompactJsonFormatter()));
    }

    public static IServiceCollection AddQuestionProcessingService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<QwenOptions>()
            .BindConfiguration(QwenOptions.SectionName)
            .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var url)
                                 && url.Scheme is "http" or "https", "Qwen:BaseUrl must be an HTTP or HTTPS URL.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.ModelName), "Qwen:ModelName is required.")
            .ValidateOnStart();

        services.AddHttpClient<IQuestionProcessingService, QwenService>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<QwenOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        services.AddFileStorageService(configuration);
        services.AddDataAccess(configuration);
        return services;
    }
}