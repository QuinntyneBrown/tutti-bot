namespace TuttiBot.Host.Security;

/// <summary>Every API route, reads included, needs the cookie and the token header (ADR 0021).</summary>
public sealed class SessionGuard(RequestDelegate next, Sessions sessions)
{
    public const string SignInPath = "/api/auth/link";

    public Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        if (path.StartsWithSegments("/api") && !path.Equals(SignInPath, StringComparison.OrdinalIgnoreCase)
            && !sessions.Accepts(context.Request.Cookies[Sessions.Cookie], context.Request.Headers[Sessions.Header]))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        return next(context);
    }
}
