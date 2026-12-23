using RepairPC.DataAccess.Implementation;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddInfrastructure(configuration)
            .AddApplication();
    }

    public static void EnsureDbCreating(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        scope.MigrateDatabase();
    }
}