using Microsoft.EntityFrameworkCore;
using RepairPC.DataAccess;
using RepairPC.DataAccess.Implementation;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionsExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, DataAccessOptions options)
    {
        return services
            .AddDbContextFactory<RepairPcContext>(x => x.UseNpgsql(options.ConnectionString));
    }
    
    public static void MigrateDatabase(this IServiceScope scope)
    {
        scope.ServiceProvider.GetRequiredService<RepairPcContext>().Database.Migrate();
    }
}