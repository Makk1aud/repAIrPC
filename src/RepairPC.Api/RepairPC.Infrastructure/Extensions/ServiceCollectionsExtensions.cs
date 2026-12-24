using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Minio;
using RepairPC.Application.Interfaces;
using RepairPC.DataAccess;
using RepairPC.DataAccess.Implementation;
using RepairPC.Infrastructure.Minio;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionsExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddDataAccess(configuration)
            .AddFileStorageService(configuration);
    }
    
    
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddDbContextFactory<RepairPcContext>(x => x.UseNpgsql(GetDataAccessOptions(configuration).ConnectionString));

    public static IServiceCollection AddFileStorageService(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetRequiredSection(MinioOptions.SectionName);
        var minioOptions = section.Get<MinioOptions>()
                           ?? throw new InvalidOperationException($"Invalid configuration section '{MinioOptions.SectionName}'.");
        services.Configure<MinioOptions>(options => section.Bind(options));

        services.AddMinio(configureClient => 
            configureClient
                .WithEndpoint(minioOptions.Endpoint)
                .WithCredentials(minioOptions.AccessKey, minioOptions.SecretKey)
                .WithSSL(minioOptions.Secure)
                .Build());
        services.AddScoped<IFileStorageService, MinioFileStorageService>();
        return services;
    }
    
    
    //TODO: Перенести работу с options в shared проект, где будут храниться все options и проверка на их получение 
    private static DataAccessOptions GetDataAccessOptions(IConfiguration configuration) =>
        configuration.GetRequiredSection(DataAccessOptions.DataAccessSectionName).Get<DataAccessOptions>()
        ?? throw new InvalidOperationException($"Invalid configuration section '{DataAccessOptions.DataAccessSectionName}'.");
    
    public static void MigrateDatabase(this IServiceScope scope)
    {
        scope.ServiceProvider.GetRequiredService<RepairPcContext>().Database.Migrate();
    }
}
