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
            .AddDbContextFactory<RepairPcContext>(x => x.UseNpgsql(GetDataAccessOptions(configuration).ConnectionString))
            .AddMinio(configuration);
    }

    private static IServiceCollection AddMinio(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MinioOptions>(options => configuration.GetSection(MinioOptions.SectionName).Bind(options));
        
        var minioOptions = configuration.GetSection(MinioOptions.SectionName).Get<MinioOptions>()
                           ?? throw new Exception("Could not find configuration section Name: " + DataAccessOptions.DataAccessSectionName);
        
        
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
        configuration.GetSection(DataAccessOptions.DataAccessSectionName).Get<DataAccessOptions>()
        ?? throw new Exception("Could not find configuration section Name: " + DataAccessOptions.DataAccessSectionName);
    
    public static void MigrateDatabase(this IServiceScope scope)
    {
        scope.ServiceProvider.GetRequiredService<RepairPcContext>().Database.Migrate();
    }
}