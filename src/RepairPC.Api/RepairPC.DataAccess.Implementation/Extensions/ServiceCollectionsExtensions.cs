using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RepairPC.DataAccess.Implementation.Extensions;

public static class ServiceCollectionsExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        return services
            .AddDbContextFactory<RepairPcContext>(x => x.UseNpgsql(connectionString));
    }
    
    public static void MigrateDatabase(this IServiceScope scope)
    {
        scope.ServiceProvider.GetRequiredService<RepairPcContext>().Database.Migrate();
    }
}