namespace FunkoApp.Shared.Infrastructure;

public static class SessionConfig
{
    public static IServiceCollection AddSessionState(
        this IServiceCollection services,
        string cookieName, string? redis = null)
    {
        //services.AddDistributedMemoryCache();
        // Comprobamos si tenemos Redis configurado
        if (string.IsNullOrWhiteSpace(redis))
        {
            // Si no tenemos Redis, utilizamos la memoria
            // de nuestra aplicación
            services.AddDistributedMemoryCache();
        }
        else
        {
            // Si tenemos Redis, almacenamos las sesiones allí
            services.AddStackExchangeRedisCache(options =>
            {
                // Dirección del servidor Redis
                options.Configuration = redis;

                // Prefijo para identificar nuestros datos
                options.InstanceName = "funko:";
            });
        }

        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(20);
            options.Cookie.Name = cookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        services.AddHttpContextAccessor();

        return services;
    }
}