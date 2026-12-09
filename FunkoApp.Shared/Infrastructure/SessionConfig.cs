namespace FunkoApp.Shared.Infrastructure;

public static class SessionConfig
{
    public static IServiceCollection AddSessionState(
        this IServiceCollection services,
        string cookieName)
    {
        services.AddDistributedMemoryCache();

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