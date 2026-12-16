namespace FunkoApp.Shared.Infrastructure;

public static class OutputCacheConfig
{
    public static IServiceCollection AddOutCacheConfig(this IServiceCollection services)
    {
        services.AddOutputCache();
        return services;
    }

    public static IApplicationBuilder UseOutputCacheConfig(this IApplicationBuilder app)
    {
        app.UseOutputCache();
        return app;
    }
}