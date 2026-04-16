namespace FlexiCore.Api.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var host = context.Request.Host.Host; // e.g. "tenantA.app.com" or "tenantA.lvh.me"
        var parts = host.Split('.');
        if (parts.Length >= 3)
        {
            context.Items["TenantId"] = parts[0];
        }
        else if (parts.Length == 2 && parts[0] != "localhost")
        {
            // e.g. tenantA.localhost in some local setups
            context.Items["TenantId"] = parts[0];
        }

        await _next(context);
    }
}
