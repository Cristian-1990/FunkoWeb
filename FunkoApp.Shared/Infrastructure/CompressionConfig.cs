using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace FunkoApp.Shared.Infrastructure;

public static class CompressionConfig
{
    public static IServiceCollection AddResponseCompressionCofig(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
            {
                options.Providers.Add<GzipCompressionProvider>();
                options.EnableForHttps = true;
            }
        );

        services.Configure<GzipCompressionProviderOptions>(optiones =>
            optiones.Level = CompressionLevel.Fastest);
        return services;
    }
}