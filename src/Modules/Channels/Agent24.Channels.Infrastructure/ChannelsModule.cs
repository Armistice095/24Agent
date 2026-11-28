using Microsoft.Extensions.DependencyInjection;

namespace Agent24.Channels.Infrastructure;

public static class ChannelsModule
{
    public static IServiceCollection AddChannelsModule(this IServiceCollection services)
    {
        // Services du module (DbContext, repositories, handlers) : ajoutés au fil des jalons.
        return services;
    }
}
