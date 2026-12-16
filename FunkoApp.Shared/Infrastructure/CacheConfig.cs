namespace FunkoApp.Shared.Infrastructure;

public static class CacheConfig
{
    public static IServiceCollection AddCaching(this IServiceCollection services)
    {
        services.AddMemoryCache();
        return services;
    }
}