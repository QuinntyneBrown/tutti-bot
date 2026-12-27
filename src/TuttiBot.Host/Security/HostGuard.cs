namespace TuttiBot.Host.Security;

/// <summary>
/// Refuses any Host that is not this loopback address, which stops DNS rebinding, and any other Origin.
/// </summary>
public sealed class HostGuard(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        var port = context.Connection.LocalPort;
        var host = context.Request.Headers.Host.ToString();
        var known = host == $"127.0.0.1:{port}" || host == $"localhost:{port}" || host == $"[::1]:{port}";
        var origin = context.Request.Headers.Origin.ToString();
        if (!known || (origin.Length > 0 && origin != $"http://{host}"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        return next(context);
    }
}
