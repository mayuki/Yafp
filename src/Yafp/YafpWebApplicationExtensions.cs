using Yafp;

// ReSharper disable once CheckNamespace
namespace Microsoft.AspNetCore.Builder;

public static class YafpWebApplicationExtensions
{
    public static void MapForwardProxy(this IApplicationBuilder app)
    {
        app.UseMiddleware<ForwardProxyMiddleware>();
    }
}