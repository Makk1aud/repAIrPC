using RepairPC.Application;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection serviceCollection)
    {
        public IServiceCollection AddApplication()
        {
            return serviceCollection
                .AddMediatR(cfg => 
                    cfg.RegisterServicesFromAssemblies(typeof(AssemblyInfo).Assembly));
        }
    }
}