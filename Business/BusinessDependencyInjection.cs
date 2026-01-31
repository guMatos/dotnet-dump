using Microsoft.Extensions.DependencyInjection;

namespace Business;

public static class BusinessDependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        // Register business services here
        return services;
    }
}
