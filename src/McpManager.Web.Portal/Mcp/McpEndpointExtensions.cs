using ModelContextProtocol.AspNetCore;

namespace McpManager.Web.Portal.Mcp;

public static class McpEndpointExtensions
{
    public static IEndpointRouteBuilder MapMcpEndpoint(this IEndpointRouteBuilder endpoints)
    {
        // Global proxy endpoint (backward compatible)
        endpoints.MapMcp("/mcp").ExcludeFromDescription();

        return endpoints;
    }

    public static IEndpointRouteBuilder MapMcpNamespaceEndpoint(
        this IEndpointRouteBuilder endpoints
    )
    {
        // Per-namespace proxy endpoint
        endpoints
            .MapMcp("/mcp/ns/{slug}")
            .RequireRateLimiting("NamespaceRateLimit")
            .ExcludeFromDescription();

        return endpoints;
    }
}
