using RepairPC.DataAccess.Implementation;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services
            .AddDataAccess(GetDataAccessOptions(configuration))
            .AddApplication();
    }

    public static void EnsureDbCreating(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        scope.MigrateDatabase();
    }
    
    private static DataAccessOptions GetDataAccessOptions(IConfiguration configuration) =>
        configuration.GetSection(DataAccessOptions.DataAccessSectionName).Get<DataAccessOptions>()
        ?? throw new Exception("Could not find configuration section Name: " + DataAccessOptions.DataAccessSectionName);
}